<?php
if (isset($_GET['iboot']) && isset($_GET['ecid'])) {
    $ramdisk = basename(strtoupper((string) $_GET['iboot']));
    $ecid = strtolower((string) $_GET['ecid']);

    // Build the URL of this deployment's own api.php (no hard-coded domain).
    $publicBase = rtrim((string) (getenv('GSMCODEPRO_PUBLIC_URL') ?: ''), '/');
    if ($publicBase === '') {
        $isHttps = (!empty($_SERVER['HTTPS']) && $_SERVER['HTTPS'] !== 'off')
            || (($_SERVER['HTTP_X_FORWARDED_PROTO'] ?? '') === 'https');
        $host = $_SERVER['HTTP_HOST'] ?? 'localhost';
        $publicBase = ($isHttps ? 'https://' : 'http://') . $host;
    }
    $apiUrl = $publicBase . '/AIO_UsbLiter8/api.php?by=admin&service=21&serial=' . urlencode($ecid);
    
    $ch = curl_init();
    curl_setopt($ch, CURLOPT_URL, $apiUrl);
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
    curl_setopt($ch, CURLOPT_TIMEOUT, 10);
    curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
    curl_setopt($ch, CURLOPT_SSL_VERIFYHOST, false);
    
    $response = curl_exec($ch);
    $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
    curl_close($ch);
    if($ecid == ""){
 	http_response_code(403);
        echo "Fuck off!";
        exit;
     }
    // Check if the API call was successful
    if ($httpCode !== 200) {
        http_response_code(503);
        echo "Service unavailable";
        exit;
    }
    
    // Parse the response (assuming it returns something like "authorized" or "unauthorized")
    $response = trim($response);
    
    // Check if authorized
    if (strtolower($response) === 'unauthorized' || strpos(strtolower($response), 'unauthorized') !== false) {
        http_response_code(403);
        echo "Forbidden: Unauthorized ECID";
        exit;
    }
    
    // If we get here, the ECID is authorized - continue with file delivery
    $storageRoot = getenv('GSMCODEPRO_STORAGE_DIR');
    $diagsDir = ($storageRoot !== false && $storageRoot !== '') ? rtrim($storageRoot, "/\\") . '/diags' : __DIR__;
    $filePath = $diagsDir . '/' . $ramdisk . '/ibss.raw';
    
    if (file_exists($filePath)) {
        header('Content-Type: application/octet-stream');
        header('Content-Disposition: attachment; filename="iskorpion.dmg"');
        header('Content-Length: ' . filesize($filePath));
        readfile($filePath);
        exit;
    } else {
        http_response_code(404);
        echo "Ramdisk file not found";
    }
} else {
    http_response_code(400);
    echo "Missing ramdisk or ecid parameter";
}
?>