<?php
declare(strict_types=1);

function GSMCodePro_env(string $name, string $default): string
{
    $value = getenv($name);
    return $value === false || $value === '' ? $default : $value;
}

define('GSMCodePro_DB_HOST', GSMCodePro_env('GSMCodePro_DB_HOST', 'localhost'));
define('GSMCodePro_DB_NAME', GSMCodePro_env('GSMCodePro_DB_NAME', ''));
define('GSMCodePro_DB_USER', GSMCodePro_env('GSMCodePro_DB_USER', ''));
define('GSMCodePro_DB_PASS', GSMCodePro_env('GSMCodePro_DB_PASS', ''));
define('GSMCodePro_DB_CHARSET', 'utf8mb4');

function GSMCodePro_respond(string $message, int $statusCode = 200): void
{
    http_response_code($statusCode);
    header('Content-Type: text/plain; charset=utf-8');
    header('Cache-Control: no-store, no-cache, must-revalidate, max-age=0');
    header('Pragma: no-cache');
    header('X-Content-Type-Options: nosniff');
    echo trim($message);
    exit;
}

if ($_SERVER['REQUEST_METHOD'] !== 'GET' && $_SERVER['REQUEST_METHOD'] !== 'POST') {
    header('Allow: GET, POST');
    GSMCodePro_respond('UNAUTHORIZED', 405);
}

$input = $_SERVER['REQUEST_METHOD'] === 'POST' ? $_POST : $_GET;

$service = isset($input['service']) ? trim((string) $input['service']) : GSMCodePro_env('GSMCodePro_SERVICE_ID', '1');
$rawSerial = isset($input['serial']) ? trim((string) $input['serial']) : trim((string) ($input['ecid'] ?? ''));

if (!preg_match('/^\d+$/', $service)) {
    GSMCodePro_respond('UNAUTHORIZED');
}

$serviceIdInt = (int) $service;

if (empty($rawSerial) || $rawSerial === 'NA' || $rawSerial === '-' || strlen($rawSerial) < 3) {
    GSMCodePro_respond('UNAUTHORIZED');
}

// Clean and normalize input
$upperSerial = strtoupper(trim($rawSerial));
$without0x   = preg_replace('/^0X/i', '', $upperSerial);
$with0xLower = '0x' . $without0x;
$with0xUpper = '0X' . $without0x;

// All variations list for robust hex/dec matching
$variants = array_values(array_unique([
    $upperSerial,
    $without0x,
    $with0xLower,
    $with0xUpper,
    trim($rawSerial),
    strtolower(trim($rawSerial))
]));

try {
    $dsn = sprintf(
        'mysql:host=%s;dbname=%s;charset=%s',
        GSMCodePro_DB_HOST,
        GSMCodePro_DB_NAME,
        GSMCodePro_DB_CHARSET
    );

    $pdo = new PDO(
        $dsn,
        GSMCodePro_DB_USER,
        GSMCodePro_DB_PASS,
        [
            PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
            PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
            PDO::ATTR_EMULATE_PREPARES => false,
            PDO::ATTR_TIMEOUT => 5,
        ]
    );

    $placeholders = implode(',', array_fill(0, count($variants), '?'));

    // Strict Query: Check ONLY for the requested service_id
    $sql = "SELECT 1 FROM serial_numbers 
            WHERE service_id = ? 
              AND (is_authorized = 1 OR is_authorized = '1') 
              AND (
                  UPPER(TRIM(serial)) IN ($placeholders)
                  OR UPPER(TRIM(REPLACE(REPLACE(serial, '0x', ''), '0X', ''))) = ?
              )
            LIMIT 1";

    $params = array_merge([$serviceIdInt], $variants, [$without0x]);
    $statement = $pdo->prepare($sql);
    $statement->execute($params);

    if ($statement->fetchColumn() !== false) {
        GSMCodePro_respond('AUTHORIZED');
    }

    GSMCodePro_respond('UNAUTHORIZED');

} catch (Throwable $exception) {
    error_log('[GSMCodePro API] Database check failed: ' . $exception->getMessage());
    GSMCodePro_respond('UNAUTHORIZED', 503);
}
