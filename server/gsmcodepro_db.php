<?php
declare(strict_types=1);

/**
 * Shared database configuration + PDO factory for GSMCode.Pro PHP endpoints.
 *
 * Variable lookup order (first non-empty value wins):
 *   host     : GSMCodePro_DB_HOST  -> MYSQL_HOST      -> localhost
 *   port     : GSMCodePro_DB_PORT  -> MYSQL_PORT      -> 3306
 *   database : GSMCodePro_DB_NAME  -> MYSQL_DATABASE  -> (empty)
 *   user     : GSMCodePro_DB_USER  -> MYSQL_USER      -> (empty)
 *   password : GSMCodePro_DB_PASS  -> MYSQL_PASSWORD  -> (empty)
 *
 * The MYSQL_* names are the ones Altare's "Connect to app" adds automatically.
 *
 * TLS: managed MySQL hosts (anything other than localhost) are contacted over
 * TLS automatically. Override with:
 *   GSMCodePro_DB_SSL_MODE = none | required | verify
 *   GSMCodePro_DB_SSL_CA   = path to a CA bundle (implies verify mode)
 *
 * First deploy: set GSMCODEPRO_DB_AUTO_INIT=1 to create the serial_numbers
 * table automatically when it is missing (safe to leave on).
 */

if (!function_exists('GSMCodePro_env')) {
    function GSMCodePro_env(string $name, string $default): string
    {
        $value = getenv($name);
        if ($value === false || $value === '') {
            $value = $_ENV[$name] ?? $_SERVER[$name] ?? null;
        }
        return $value === null || $value === '' ? $default : (string) $value;
    }
}

if (!function_exists('GSMCodePro_db_settings')) {
    function GSMCodePro_db_settings(): array
    {
        $host = trim(GSMCodePro_env('GSMCodePro_DB_HOST', GSMCodePro_env('MYSQL_HOST', 'localhost')));
        $port = trim(GSMCodePro_env('GSMCodePro_DB_PORT', GSMCodePro_env('MYSQL_PORT', '3306')));
        $name = trim(GSMCodePro_env('GSMCodePro_DB_NAME', GSMCodePro_env('MYSQL_DATABASE', '')));
        $user = trim(GSMCodePro_env('GSMCodePro_DB_USER', GSMCodePro_env('MYSQL_USER', '')));
        $pass = GSMCodePro_env('GSMCodePro_DB_PASS', GSMCodePro_env('MYSQL_PASSWORD', ''));
        $sslCa = trim(GSMCodePro_env('GSMCodePro_DB_SSL_CA', ''));
        $sslMode = strtolower(trim(GSMCodePro_env('GSMCodePro_DB_SSL_MODE', '')));

        if ($sslMode === '') {
            $isLocal = in_array(strtolower($host), array('localhost', '127.0.0.1', '::1'), true);
            $sslMode = (!$isLocal || $port !== '3306') ? 'required' : 'none';
        }

        return array(
            'host' => $host,
            'port' => $port,
            'name' => $name,
            'user' => $user,
            'pass' => $pass,
            'ssl_mode' => $sslMode,
            'ssl_ca' => $sslCa,
        );
    }
}

if (!function_exists('GSMCodePro_db_ensure_schema')) {
    function GSMCodePro_db_ensure_schema(PDO $pdo): void
    {
        $pdo->exec(
            "CREATE TABLE IF NOT EXISTS serial_numbers (
                id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
                serial VARCHAR(64) NOT NULL,
                service_id INT NOT NULL DEFAULT 1,
                is_authorized TINYINT(1) NOT NULL DEFAULT 0,
                created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                PRIMARY KEY (id),
                KEY idx_serial_service (service_id, serial),
                KEY idx_service_authorized (service_id, is_authorized)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci"
        );
    }
}

if (!function_exists('GSMCodePro_db')) {
    function GSMCodePro_db(): PDO
    {
        $cfg = GSMCodePro_db_settings();
        $dsn = sprintf(
            'mysql:host=%s;port=%s;dbname=%s;charset=utf8mb4',
            $cfg['host'],
            $cfg['port'],
            $cfg['name']
        );

        $options = array(
            PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
            PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            PDO::ATTR_EMULATE_PREPARES => false,
            PDO::ATTR_TIMEOUT => 5,
        );

        if ($cfg['ssl_mode'] !== 'none') {
            $ca = $cfg['ssl_ca'];
            if ($ca === '' && is_readable('/etc/ssl/certs/ca-certificates.crt')) {
                $ca = '/etc/ssl/certs/ca-certificates.crt';
            }
            if ($ca !== '' && defined('PDO::MYSQL_ATTR_SSL_CA')) {
                $options[PDO::MYSQL_ATTR_SSL_CA] = $ca;
            }
            if (defined('PDO::MYSQL_ATTR_SSL_VERIFY_SERVER_CERT')) {
                $options[PDO::MYSQL_ATTR_SSL_VERIFY_SERVER_CERT] = ($cfg['ssl_mode'] === 'verify' || $cfg['ssl_ca'] !== '');
            }
        }

        $pdo = new PDO($dsn, $cfg['user'], $cfg['pass'], $options);

        if (strtolower(GSMCodePro_env('GSMCODEPRO_DB_AUTO_INIT', '0')) === '1') {
            GSMCodePro_db_ensure_schema($pdo);
        }

        return $pdo;
    }
}
