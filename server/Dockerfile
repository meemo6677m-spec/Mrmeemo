# GSMCode.Pro server image for Altare Docker Apps (PHP 8.3 + Apache)
FROM php:8.3-apache

# PDO MySQL driver + CA certificates for TLS connections to managed MySQL
RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates \
    && rm -rf /var/lib/apt/lists/* \
    && docker-php-ext-install pdo_mysql

# PHP runtime settings
COPY php-custom.ini /usr/local/etc/php/conf.d/zz-gsmcodepro.ini

# Uploaded / generated files are served through PHP endpoints only, never directly
COPY apache-storage-deny.conf /etc/apache2/conf-available/gsmcodepro-storage.conf
RUN a2enconf gsmcodepro-storage

# Application files
RUN rm -f /var/www/html/index.html /var/www/html/index.php
COPY CheckSN.php version.php download.txt gsmcodepro_db.php /var/www/html/
COPY AIO_UsbLiter8 /var/www/html/AIO_UsbLiter8
COPY AIO_A5_A19 /var/www/html/AIO_A5_A19

# Persistent folder (mount Altare's Data folder at /var/www/html/storage)
RUN mkdir -p /var/www/html/storage/ramdisk /var/www/html/storage/Passcode /var/www/html/storage/diags \
    && chown -R www-data:www-data /var/www/html/storage

COPY docker-entrypoint.sh /usr/local/bin/gsmcodepro-entrypoint.sh
RUN chmod +x /usr/local/bin/gsmcodepro-entrypoint.sh

EXPOSE 80
ENTRYPOINT ["gsmcodepro-entrypoint.sh"]
CMD ["apache2-foreground"]
