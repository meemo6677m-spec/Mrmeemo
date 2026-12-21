<?php
declare(strict_types=1);

require_once dirname(__DIR__) . '/gsmcodepro_db.php';

define('GSMCodePro_SERVICE_ID', (int) GSMCodePro_env('GSMCodePro_SERVICE_ID', '21'));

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
$service = isset($input['service']) ? trim((string) $input['service']) : (string) GSMCodePro_SERVICE_ID;
$ecid = isset($input['serial']) ? trim((string) $input['serial']) : trim((string) ($input['ecid'] ?? ''));

if (!preg_match('/^\d+$/', $service) || (int) $service !== GSMCodePro_SERVICE_ID) {
    GSMCodePro_respond('UNAUTHORIZED');
}

if (!preg_match('/^(?:0[xX])?[0-9a-fA-F]{1,32}$/', $ecid)) {
    GSMCodePro_respond('UNAUTHORIZED');
}

$ecidWithoutPrefix = preg_replace('/^0[xX]/', '', $ecid);
if ($ecidWithoutPrefix === null || $ecidWithoutPrefix === '') {
    GSMCodePro_respond('UNAUTHORIZED');
}

$ecidWithoutPrefix = strtoupper($ecidWithoutPrefix);
$ecidWithLowerPrefix = '0x' . $ecidWithoutPrefix;
$ecidWithUpperPrefix = '0X' . $ecidWithoutPrefix;

try {
    $pdo = GSMCodePro_db();

    $statement = $pdo->prepare(
        "SELECT 1
         FROM serial_numbers
         WHERE service_id = ?
           AND (is_authorized = 1 OR is_authorized = '1')
           AND UPPER(TRIM(serial)) IN (?, ?, ?)
         LIMIT 1"
    );
    $statement->execute([
        GSMCodePro_SERVICE_ID,
        $ecidWithoutPrefix,
        strtoupper($ecidWithLowerPrefix),
        $ecidWithUpperPrefix,
    ]);

    GSMCodePro_respond($statement->fetchColumn() !== false ? 'AUTHORIZED' : 'UNAUTHORIZED');
} catch (Throwable $exception) {
    error_log('[GSMCodePro API] Database check failed: ' . $exception->getMessage());
    GSMCodePro_respond('UNAUTHORIZED', 503);
}
