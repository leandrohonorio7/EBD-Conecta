#!/bin/bash
set -euo pipefail

APP_DIR=/opt/ebd-conecta
BACKUP_DIR=/var/backups/ebd-conecta-db
ENV_FILE=$APP_DIR/.env
RELEASE_TAG=${RELEASE_TAG:-latest}

apt-get update
DEBIAN_FRONTEND=noninteractive apt-get install -y docker.io docker-compose-v2 nginx certbot python3-certbot-nginx postgresql-client
systemctl enable --now docker
systemctl enable --now nginx

install -d -m 0755 /etc/postgresql/16/main/conf.d
echo "listen_addresses = '127.0.0.1,172.17.0.1'" > /etc/postgresql/16/main/conf.d/ebd.conf
if ! grep -q '^host ebd_conecta_db ebd_app 172.16.0.0/12 scram-sha-256' /etc/postgresql/16/main/pg_hba.conf; then
  echo "host ebd_conecta_db ebd_app 172.16.0.0/12 scram-sha-256" >> /etc/postgresql/16/main/pg_hba.conf
fi
systemctl restart postgresql@16-main

if command -v ufw >/dev/null && ufw status | grep -q 'Status: active'; then
  ufw allow from 172.16.0.0/12 to any port 5432 proto tcp
fi

install -d -m 0750 "$APP_DIR"
install -d -m 0700 "$BACKUP_DIR"
chmod 0600 "$ENV_FILE"

POSTGRES_APP_USER=$(sed -n 's/^POSTGRES_APP_USER=//p' "$ENV_FILE")
POSTGRES_APP_PASSWORD=$(sed -n 's/^POSTGRES_APP_PASSWORD=//p' "$ENV_FILE")
PRODUCTION_POSTGRES_CONNECTION=$(sed -n 's/^PRODUCTION_POSTGRES_CONNECTION=//p' "$ENV_FILE")
MIGRATION_POSTGRES_CONNECTION=$(printf '%s' "$PRODUCTION_POSTGRES_CONNECTION" | sed 's/Host=host\.docker\.internal/Host=127.0.0.1/')
MIGRATION_POSTGRES_CONNECTION="${MIGRATION_POSTGRES_CONNECTION};Timeout=15;CommandTimeout=15"

sudo -u postgres psql -v ON_ERROR_STOP=1 <<SQL
DO \$\$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = '$POSTGRES_APP_USER') THEN
        CREATE ROLE $POSTGRES_APP_USER LOGIN PASSWORD '$POSTGRES_APP_PASSWORD';
    ELSE
        ALTER ROLE $POSTGRES_APP_USER WITH LOGIN PASSWORD '$POSTGRES_APP_PASSWORD';
    END IF;
END
\$\$;
SQL

if ! sudo -u postgres psql -tAc "SELECT 1 FROM pg_database WHERE datname='ebd_conecta_db'" | grep -q 1; then
  sudo -u postgres createdb --owner="$POSTGRES_APP_USER" ebd_conecta_db
fi

sudo -u postgres psql -v ON_ERROR_STOP=1 -d ebd_conecta_db <<SQL
ALTER SCHEMA public OWNER TO $POSTGRES_APP_USER;
GRANT ALL PRIVILEGES ON DATABASE ebd_conecta_db TO $POSTGRES_APP_USER;
GRANT ALL PRIVILEGES ON SCHEMA public TO $POSTGRES_APP_USER;
SQL

BACKUP_FILE="$BACKUP_DIR/ebd_conecta_db-$(date -u +%Y%m%d-%H%M%S).dump"
sudo -u postgres pg_dump -Fc ebd_conecta_db > "$BACKUP_FILE"
chmod 0600 "$BACKUP_FILE"

cd "$APP_DIR"
docker load -i "$APP_DIR/ebd-conecta-api.tar"
docker load -i "$APP_DIR/ebd-conecta-pwa.tar"

docker run --rm \
  --network host \
  --entrypoint /app/migrations-bundle \
  --env "ConnectionStrings__DefaultConnection=$MIGRATION_POSTGRES_CONNECTION" \
  "ebd-conecta-api:$RELEASE_TAG"

docker rm -f ebd-conecta-api-1 ebd-conecta-pwa-1 >/dev/null 2>&1 || true
RELEASE_TAG="$RELEASE_TAG" docker compose --env-file "$ENV_FILE" -f docker-compose.prod.yml up -d --force-recreate --remove-orphans

cat > /etc/nginx/sites-available/ebd-conecta <<'NGINX'
server {
    listen 80;
    listen [::]:80;
    server_name app.leoapp.cloud;

    location = / {
        return 301 /ebd-conecta/;
    }

    location = /conexao-igreja {
        return 301 /ebd-conecta/;
    }

    location = /conexao-igreja/ {
        return 301 /ebd-conecta/;
    }

    location = /ebd-conecta/sw.js {
        add_header Cache-Control "no-cache, no-store, must-revalidate";
        proxy_pass http://127.0.0.1:5173;
    }

    location = /ebd-conecta/ {
        add_header Cache-Control "no-cache, no-store, must-revalidate";
        proxy_pass http://127.0.0.1:5173;
    }

    location / {
        proxy_pass http://127.0.0.1:5173;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    }
}

server {
    listen 80;
    listen [::]:80;
    server_name api.leoapp.cloud;

    location / {
        proxy_pass http://127.0.0.1:8080;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    }
}
NGINX

ln -sfn /etc/nginx/sites-available/ebd-conecta /etc/nginx/sites-enabled/ebd-conecta
nginx -t
systemctl reload nginx

if getent hosts app.leoapp.cloud >/dev/null && getent hosts api.leoapp.cloud >/dev/null; then
  certbot --nginx --non-interactive --agree-tos --redirect \
    -d app.leoapp.cloud -d api.leoapp.cloud || true
  systemctl reload nginx
fi

curl --fail --silent --show-error --retry 60 --retry-delay 3 --retry-all-errors --retry-connrefused http://127.0.0.1:8080/api/v1/health >/dev/null
curl --fail --silent --show-error --retry 60 --retry-delay 3 --retry-all-errors --retry-connrefused http://127.0.0.1:5173/ebd-conecta/ >/dev/null

find "$BACKUP_DIR" -mindepth 1 -maxdepth 1 -type f -printf '%T@ %p\n' | sort -nr | cut -d' ' -f2- | tail -n +11 | xargs -r rm -f

echo "EBD-Conecta release $RELEASE_TAG deployed"
