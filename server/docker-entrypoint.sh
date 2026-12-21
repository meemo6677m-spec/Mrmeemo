#!/bin/sh
set -e

# Altare mounts the persistent "Data folder" at /var/www/html/storage.
# Make sure the runtime folders exist and are writable by Apache (www-data).
STORAGE="${GSMCODEPRO_STORAGE_DIR:-/var/www/html/storage}"
mkdir -p "$STORAGE/ramdisk" "$STORAGE/Passcode" "$STORAGE/diags"

if [ "$(id -u)" = "0" ]; then
    chown -R www-data:www-data "$STORAGE" 2>/dev/null || true
fi
chmod -R u+rwX,g+rwX,o+rwX "$STORAGE" 2>/dev/null || true

exec "$@"
