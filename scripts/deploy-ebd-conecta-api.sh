#!/bin/bash
set -euo pipefail

TARGET=/var/www/ebd-conecta
BACKUP_ROOT=/var/backups/ebd-conecta
BACKUP_NAME="ebd-conecta-$(date -u +%Y%m%d-%H%M%S)-$$"
BACKUP="$BACKUP_ROOT/$BACKUP_NAME"
STAGING=/tmp/ebd-conecta-deploy
ARCHIVE=/tmp/ebd-conecta-api.tar.gz

install -d -m 0755 "$TARGET" "$BACKUP_ROOT" "$STAGING"
if [ -n "$(find "$TARGET" -mindepth 1 -maxdepth 1 -print -quit 2>/dev/null)" ]; then
  mkdir -p "$BACKUP"
  cp -a "$TARGET/." "$BACKUP/"
fi
rm -rf "$STAGING"
mkdir -p "$STAGING"
tar -xzf "$ARCHIVE" -C "$STAGING"
rm -rf "$TARGET"/* "$TARGET"/.[!.]* "$TARGET"/..?* 2>/dev/null || true
cp -a "$STAGING/." "$TARGET/"
chown -R www-data:www-data "$TARGET"
find "$TARGET" -type d -exec chmod 0755 {} +
find "$TARGET" -type f -exec chmod 0644 {} +

nginx -t
systemctl reload nginx

curl --fail --silent --show-error --header 'Host: lsee.leoapp.cloud' http://127.0.0.1/ebd-conecta/ -o /dev/null

find "$BACKUP_ROOT" -mindepth 1 -maxdepth 1 -type d -printf '%T@ %p\n' | sort -nr | cut -d' ' -f2- | tail -n +6 | xargs -r rm -rf
rm -rf "$STAGING" "$ARCHIVE"

echo "Deploy concluído: $TARGET ($BACKUP_NAME)"
