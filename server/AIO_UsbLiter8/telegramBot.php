<?php
class TelegramNotifications
{
    private $botToken;
    private $groupChatId;
    private $privateChatId;
    private $defaultThreadId;
    private $lastApiError = '';
    public function __construct($botToken, $groupChatId, $privateChatId, $defaultThreadId = "72338")
    {
        $this->botToken = $botToken;
        $this->groupChatId = $groupChatId;
        $this->privateChatId = $privateChatId;
        $this->defaultThreadId = $defaultThreadId;
    }
    public function sendActivationSuccess($deviceModel, $serialNumber, $iosVersion, $activationTime, $screenshot = null, $messageThreadId = null)
    {
        // Use default thread ID if none provided
        if ($messageThreadId === null) {
            $messageThreadId = $this->defaultThreadId;
        }
        $message = "GSMCode PRO Ramdisk A12-A13 ✅ *Activation SUCCESS*\n\n".
        "📱 <b>Model:</b> $deviceModel\n" .
        "🔢 <b>Serial:</b> <code>$serialNumber</code>\n" .
        "⚙️ <b>iOS Version:</b> $iosVersion\n" .
        "🕒 <b>Activation Time:</b> $activationTime\n\n" .
        "🌐 <b>www.gsmcode.pro</b>";
        if ($screenshot) {
            $privateSent = $this->sendPhotoWithCaption($message, $screenshot, $this->privateChatId, $messageThreadId, 'HTML');
            $groupSent = ($this->groupChatId !== $this->privateChatId) ? $this->sendPhotoWithCaption($message, $screenshot, $this->groupChatId, $messageThreadId, 'HTML') : true;
        } else {
            $privateSent = $this->sendMessage($message, $this->privateChatId, $messageThreadId, 'HTML');
            $groupSent = ($this->groupChatId !== $this->privateChatId) ? $this->sendMessage($message, $this->groupChatId, $messageThreadId, 'HTML') : true;
        }
        return $privateSent || $groupSent;
    }
    public function sendActivationError($deviceModel, $serialNumber, $iosVersion, $activationTime, $screenshot = null, $messageThreadId = null)
    {
        // Use default thread ID if none provided
        if ($messageThreadId === null) {
            $messageThreadId = $this->defaultThreadId;
        }
        $message = "❌ *Device Activation Error* ❌\n\n" .
            "📱 *Model:* $deviceModel\n" .
            "🔢 *Serial:* $serialNumber\n" .
            "⚙️ *iOS Version:* $iosVersion\n" .
            "🕒 *Activation Time:* $activationTime\n\n" .
            "🌐 *www.gsmcode.pro*";
        if ($screenshot) {
            return $this->sendPhotoWithCaption($message, $screenshot, $this->privateChatId);
        } else {
            return $this->sendMessage($message, $this->privateChatId);
        }
    }
    public function sendToolUsage($action, $details = "", $screenshot = null, $messageThreadId = null)
    {
        if ($messageThreadId === null) {
            $messageThreadId = $this->defaultThreadId;
        }
        $message = "🔧 *Tool Usage Alert*\n\n" .
            "📋 *Action:* $action\n" .
            "📝 *Details:* $details\n" .
            "🕒 *Time:* " . date('Y-m-d H:i:s');
        if ($screenshot) {
            return $this->sendPhotoWithCaption($message, $screenshot, $this->groupChatId, $messageThreadId);
        } else {
            return $this->sendMessage($message, $this->groupChatId, $messageThreadId);
        }
    }
    public function sendErrorAlert($errorMessage, $deviceInfo = "", $screenshot = null, $logFile = null, $logFileName = null, $caption = null)
    {
        $message = $caption ?: "❌ *Activation Error*\n\n" .
            "⚠️ *Error:* $errorMessage\n" .
            "📱 *Device:* $deviceInfo\n" .
            "🕒 *Time:* " . date('Y-m-d H:i:s');
        if ($screenshot && $logFile) {
            return $this->sendPhotoWithDocument($message, $screenshot, $logFile, $logFileName, $this->privateChatId);
        } elseif ($screenshot) {
            return $this->sendPhotoWithCaption($message, $screenshot, $this->privateChatId);
        } elseif ($logFile) {
            return $this->sendDocumentWithCaption($message, $logFile, $logFileName, $this->privateChatId);
        } else {
            return $this->sendMessage($message, $this->privateChatId);
        }
    }
    public function sendScreenshot($caption = "", $screenshot = null, $messageThreadId = null)
    {
        if ($messageThreadId === null) {
            $messageThreadId = $this->defaultThreadId;
        }
        $message = "📸 *Tool Screenshot*\n\n" .
            "📝 *Caption:* $caption\n" .
            "🕒 *Time:* " . date('Y-m-d H:i:s');
        if ($screenshot) {
            return $this->sendPhotoWithCaption($message, $screenshot, $this->groupChatId, $messageThreadId);
        } else {
            return $this->sendMessage("❌ No screenshot provided", $this->groupChatId, $messageThreadId);
        }
    }
    private function sendMessage($text, $chatId, $messageThreadId = null, $parseMode = 'Markdown')
    {
        $url = "https://api.telegram.org/bot{$this->botToken}/sendMessage";
        $data = [
            'chat_id' => $chatId,
            'text' => $text,
            'parse_mode' => $parseMode,
            'disable_web_page_preview' => true
        ];
        if (!empty($messageThreadId) && $chatId == $this->groupChatId) {
            $data['message_thread_id'] = $messageThreadId;
        }
        $ch = curl_init();
        curl_setopt($ch, CURLOPT_URL, $url);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, http_build_query($data));
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
        curl_setopt($ch, CURLOPT_TIMEOUT, 30);
        $result = curl_exec($ch);
        $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
        $curlError = curl_error($ch);
        curl_close($ch);
        if ($httpCode !== 200 && isset($data['message_thread_id'])) {
            unset($data['message_thread_id']);
            $ch = curl_init();
            curl_setopt($ch, CURLOPT_URL, $url);
            curl_setopt($ch, CURLOPT_POST, true);
            curl_setopt($ch, CURLOPT_POSTFIELDS, http_build_query($data));
            curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
            curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
            curl_setopt($ch, CURLOPT_TIMEOUT, 30);
            $result = curl_exec($ch);
            $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
            $curlError = curl_error($ch);
            curl_close($ch);
        }
        if ($result !== false) {
            $decoded = json_decode($result, true);
            if (is_array($decoded) && isset($decoded['ok']) && $decoded['ok'] === false) {
                $this->lastApiError = isset($decoded['description']) ? $decoded['description'] : 'Telegram API returned error';
            } elseif ($httpCode !== 200) {
                $this->lastApiError = "HTTP $httpCode: " . substr((string)$result, 0, 200);
            }
        } elseif ($curlError) {
            $this->lastApiError = 'cURL: ' . $curlError;
        }
        return $httpCode === 200 && $result !== false;
    }
    private function sendPhotoWithCaption($caption, $photoData, $chatId, $messageThreadId = null, $parseMode = 'Markdown')
    {
        $url = "https://api.telegram.org/bot{$this->botToken}/sendPhoto";
        $imageData = base64_decode($photoData);
        if ($imageData === false) {
            return $this->sendMessage($caption . "\n\n❌ *Failed to process screenshot*", $chatId, $messageThreadId, $parseMode);
        }
        $tempFile = tempnam(sys_get_temp_dir(), 'telegram_img');
        file_put_contents($tempFile, $imageData);
        $data = [
            'chat_id' => $chatId,
            'caption' => $caption,
            'parse_mode' => $parseMode,
            'photo' => new CURLFile($tempFile, 'image/png', 'screenshot.png')
        ];
        if (!empty($messageThreadId) && $chatId == $this->groupChatId) {
            $data['message_thread_id'] = $messageThreadId;
        }
        $ch = curl_init();
        curl_setopt($ch, CURLOPT_URL, $url);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, $data);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
        curl_setopt($ch, CURLOPT_TIMEOUT, 30);
        $result = curl_exec($ch);
        $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
        curl_close($ch);
        unlink($tempFile);
        return $httpCode === 200 && $result !== false;
    }
    private function sendDocumentWithCaption($caption, $documentData, $fileName, $chatId, $messageThreadId = null)
    {
        $url = "https://api.telegram.org/bot{$this->botToken}/sendDocument";
        $fileData = base64_decode($documentData);
        if ($fileData === false) {
            return $this->sendMessage($caption . "\n\n❌ *Failed to process log file*", $chatId, $messageThreadId);
        }
        $tempFile = tempnam(sys_get_temp_dir(), 'telegram_log');
        file_put_contents($tempFile, $fileData);
        $data = [
            'chat_id' => $chatId,
            'caption' => $caption,
            'parse_mode' => 'Markdown',
            'document' => new CURLFile($tempFile, 'text/plain', $fileName)
        ];
        if (!empty($messageThreadId) && $chatId == $this->groupChatId) {
            $data['message_thread_id'] = $messageThreadId;
        }
        $ch = curl_init();
        curl_setopt($ch, CURLOPT_URL, $url);
        curl_setopt($ch, CURLOPT_POST, true);
        curl_setopt($ch, CURLOPT_POSTFIELDS, $data);
        curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
        curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, false);
        curl_setopt($ch, CURLOPT_TIMEOUT, 30);
        $result = curl_exec($ch);
        $httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);
        curl_close($ch);
        unlink($tempFile);
        return $httpCode === 200 && $result !== false;
    }
    private function sendPhotoWithDocument($caption, $photoData, $documentData, $fileName, $chatId, $messageThreadId = null)
    {
        $photoSuccess = $this->sendPhotoWithCaption($caption, $photoData, $chatId, $messageThreadId);
        if ($photoSuccess) {
            $documentCaption = "📄 *Log File: $fileName*";
            return $this->sendDocumentWithCaption($documentCaption, $documentData, $fileName, $chatId, $messageThreadId);
        }
        return false;
    }
    public function getLastError()
    {
        if (!empty($this->lastApiError)) {
            return $this->lastApiError;
        }
        return "Error sending notification.";
    }
}
// Main request handler
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $input = json_decode(file_get_contents('php://input'), true);
    if (!is_array($input)) {
        $input = [];
    }
    $botToken = trim((string) (getenv('GSMCODEPRO_TELEGRAM_BOT_TOKEN') ?: ''));
    $groupChatId = trim((string) (getenv('GSMCODEPRO_TELEGRAM_GROUP_CHAT_ID') ?: ''));
    $privateChatId = trim((string) (getenv('GSMCODEPRO_TELEGRAM_PRIVATE_CHAT_ID') ?: ''));
    $envThreadId = trim((string) (getenv('GSMCODEPRO_TELEGRAM_THREAD_ID') ?: ''));
    $defaultThreadId = $envThreadId !== '' ? $envThreadId : null;
    if ($botToken === '') {
        header('Content-Type: application/json');
        echo json_encode(['success' => false, 'error' => 'Telegram bot token is not configured.']);
        exit;
    }
    $telegram = new TelegramNotifications($botToken, $groupChatId, $privateChatId, $defaultThreadId);
    $action = $input['action'] ?? '';
    $screenshot = $input['screenshot'] ?? null;
    $messageThreadId = $input['message_thread_id'] ?? null;
    $logFile = $input['log_file'] ?? null;
    $logFileName = $input['log_file_name'] ?? 'error_log.log';
    $caption = $input['caption'] ?? null;
    $response = false;
    switch ($action) {
        case 'activation_success':
        case 'hello_nochange_success':
            $deviceModel = $input['device_model'] ?? '';
            if ($action === 'hello_nochange_success' && strpos($deviceModel, '[No SN Change]') === false) {
                $deviceModel .= " [No SN Change]";
            }
            $iosVersion = $input['ios_version'] ?? '';
            $response = $telegram->sendActivationSuccess(
                $deviceModel,
                $input['serial_number'] ?? '',
                $iosVersion,
                $input['activation_time'] ?? '',
                $screenshot,
                $messageThreadId
            );
            break;
        case 'activation_error':
        case 'hello_nochange_error':
            $deviceModel = $input['device_model'] ?? '';
            if ($action === 'hello_nochange_error' && strpos($deviceModel, '[No SN Change]') === false) {
                $deviceModel .= " [No SN Change]";
            }
            $response = $telegram->sendActivationError(
                $deviceModel,
                $input['serial_number'] ?? '',
                $input['ios_version'] ?? '',
                $input['activation_time'] ?? '',
                $screenshot,
                $messageThreadId
            );
            break;
        case 'tool_usage':
            $response = $telegram->sendToolUsage(
                $input['action_type'] ?? '',
                $input['details'] ?? '',
                $screenshot,
                $messageThreadId
            );
            break;
        case 'error_alert':
        case 'error_alert_screenshot':
            $response = $telegram->sendErrorAlert(
                $input['error_message'] ?? '',
                $input['device_info'] ?? '',
                $screenshot,
                $logFile,
                $logFileName,
                $caption
            );
            break;
        case 'screenshot':
            $response = $telegram->sendScreenshot(
                $input['details'] ?? '',
                $screenshot,
                $messageThreadId
            );
            break;
        default:
            $response = false;
    }
    header('Content-Type: application/json');
    $res_data = ['success' => $response];
    if (!$response) {
        $res_data['error'] = $telegram->getLastError();
    }
    echo json_encode($res_data);
    exit;
}
?>