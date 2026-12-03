#!/bin/bash
set -euo pipefail

install -d -m 0755 /var/www/ebd-conecta
rm -rf /var/www/ebd-conecta/* /var/www/ebd-conecta/.[!.]* /var/www/ebd-conecta/..?* 2>/dev/null || true
mkdir -p /var/www/ebd-conecta
tar -xzf /tmp/ebd-conecta-prototipo.tar.gz -C /var/www/ebd-conecta
chown -R www-data:www-data /var/www/ebd-conecta
find /var/www/ebd-conecta -type d -exec chmod 0755 {} +
find /var/www/ebd-conecta -type f -exec chmod 0644 {} +

install -d -m 0755 /etc/nginx/snippets
install -m 0644 /tmp/ebd-conecta-nginx.conf /etc/nginx/snippets/ebd-conecta.conf

backup="/etc/nginx/sites-available/lsee.bak.$(date +%Y%m%d-%H%M%S)"
cp -a /etc/nginx/sites-available/lsee "$backup"

if ! grep -q 'include snippets/ebd-conecta.conf;' /etc/nginx/sites-available/lsee; then
  sed -i '/^[[:space:]]*server_name lsee\.leoapp\.cloud;$/a\    include snippets/ebd-conecta.conf;' /etc/nginx/sites-available/lsee
fi

nginx -t
systemctl reload nginx

rm -f /tmp/ebd-conecta-prototipo.tar.gz /tmp/ebd-conecta-nginx.conf /tmp/deploy-ebd-conecta.sh
