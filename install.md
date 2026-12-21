# Installation & Server Setup Guide (`install.md`)

This guide provides step-by-step instructions for setting up the server files, configuring client URLs, and compiling the Apple AIO Tool.

---

## Quick Setup Summary

```
1. Upload "ServerData" folder contents to your web server (HTTPS required).
2. Update domain URLs in the C# source code files.
3. Open `GCPro.sln` in Visual Studio 2022 and Build in Release mode.
4. Distribute the compiled `.exe` along with the `x64/` folder.
```

---

## Step 1: Server-Side Deployment (`ServerData`)

Inside this source code package, you will find a folder named **`ServerData`**. This folder contains all the necessary backend PHP scripts, API endpoints, and directory structures required by the tool.

### 1.1 Uploading Files
Upload all folders and files from `ServerData/` to your web server's public root (`public_html` or `wwwroot`):

```
public_html/
├── CheckSN.php                  # Serial authorization script (Root)
├── version.php                  # Version checker API (Root)
├── WinRa1n2.1.zip               # Jailbreak helper package (Root)
│
├── AIO_A5_A19/
│   └── bypass/
│       ├── ramdisk/             # Ramdisk downloads
│       ├── backup/              # Passcode backup payloads
│       ├── oldgestalt/          # Gestalt bypass files
│       ├── sn/                  # SN registration
│       ├── jailbreak/           # Jailbreak assets
│       ├── baseband/            # Baseband files
│       └── mdm/                 # MDM bypass profiles
│
└── AIO_UsbLiter8/
    ├── ramdisk/
    │   └── index.php            # A12+ Ramdisk dynamic loader
    ├── backup/                  # Passcode tickets storage
    ├── diags/                   # Diagnostics assets
    └── telegramBot.php          # Telegram notifications webhook
```

### 1.2 Web Server Requirements
* **Web Server:** Apache / Nginx / LiteSpeed.
* **PHP Version:** PHP 7.4, 8.0, 8.1, 8.2, or 8.3.
* **PHP Extensions:** `curl`, `json`, `openssl`, `mbstring`, `zip`.
* **SSL Certificate:** A valid **HTTPS (SSL)** certificate is **strictly required**. Free certificates from Let's Encrypt or Cloudflare are fully supported.
* **Permissions:** Ensure upload/backup folders have write permissions:
  ```bash
  chmod -R 755 public_html/
  chmod -R 777 public_html/AIO_UsbLiter8/backup/
  ```

### 1.3 Configuring `CheckSN.php`
* **Server Path:** `public_html/CheckSN.php`
* **Purpose:** Validates whether the connected device's serial number is authorized to use the tool.
* **Incoming Request:** `GET https://your-domain.com/CheckSN.php?service=1&serial=F2LXXXXX`
* **Response:**
  * Return `AUTHORIZED` if the serial is registered/paid.
  * Return `UNAUTHORIZED` if not registered.
  * *Important:* Ensure no HTML tags, spaces, or blank newlines are sent before/after the response. Use `trim()` in PHP.

### 1.4 Configuring `version.php`
* **Server Path:** `public_html/version.php`
* **Purpose:** Provides the latest tool version number for automatic update checks.
* **Incoming Request:** `GET https://your-domain.com/version.php`
* **Response:**
  * Plain text containing the latest version number (e.g. `7` or `7.0`).

---

## Step 2: Client-Side Configuration (`server.json`)

All server addresses are read at runtime from **`server.json` located next to `GSMCode.pro_AIO.exe`** (the build copies the template from `GSMCode.Pro DataTool\server.json` to the output folder). No source code changes are required to move to a new server:

```json
{
  "baseUrl": "https://your-domain.com/",
  "helloUrl": ""
}
```

* **`baseUrl`** *(required)* – root URL of your server. A trailing `/` is added automatically.
* **`helloUrl`** *(optional)* – override for the Hello ticket endpoint. When empty it defaults to `{baseUrl}A12A13/hello-nochange/`.

All endpoints are derived from `baseUrl` in one place (`ServerConfig.cs`):

| Constant / endpoint | Value |
| :--- | :--- |
| `ServerBase` (A12/A13 engine) | `{baseUrl}AIO_UsbLiter8/` |
| `HelloUrl` | `{baseUrl}A12A13/hello-nochange/` (or `helloUrl` if set) |
| `CheckUrl` | `{baseUrl}CheckSN.php` |
| `VersionUrl` | `{baseUrl}version.php` |
| Legacy links (`Form1.cs`) | `{baseUrl}AIO_A5_A19/bypass/...` |
| `Purplelink` | `{baseUrl}Datatool/bypassNew/purple/` |
| Device images | `{baseUrl}other/images.php?` |
| Resellers / site pages | `{baseUrl}#resellers`, `{baseUrl}plist`, `{baseUrl}support`, `{baseUrl}tools`, `{baseUrl}unlimited` |

While `baseUrl` is empty or still contains `your-domain.com`, the tool considers itself **not configured**: it logs a clear message (`Server is not configured...`) and skips authorization checks, version checks, device image downloads and Telegram notifications instead of calling a placeholder host.

> The old hard-coded `your-domain.com` literals that used to live in `GCRamdiskA12A13_Files.cs`, `GSMCodePro_check.cs`, `Form1.cs`, `Purple.cs` and `GC_DeviceImageService.cs` were removed and now read from `GCPro.ServerConfig`.

---

## Step 3: Compiling the Project

### 3.1 Requirements
* **Option A – Command line (no Visual Studio needed):** .NET SDK 8 (or newer). The project references the `Microsoft.NETFramework.ReferenceAssemblies` NuGet package, so the .NET Framework 4.8 targeting pack does not need to be installed separately.
* **Option B – Visual Studio 2022** (Community, Professional, or Enterprise) with the `.NET desktop development` workload.

### 3.2 Build Steps (CLI)
```powershell
cd "GSMCode.Pro DataTool"
dotnet build GCPro.csproj -c Release -p:Platform=x64
```
Output: `GSMCode.Pro DataTool\bin\Release\GSMCode.pro_AIO.exe` (+ `server.json`).

> Note: Costura weaving is configured in `FodyWeavers.xml` (`<Costura />`), which embeds the managed dependencies into the executable.

### 3.3 Build Steps (Visual Studio)
1. Double-click `GCPro.sln` inside `GSMCode.Pro DataTool` to open the solution in Visual Studio 2022.
2. In the top toolbar, set the Build Configuration to **`Release`** and Platform to **`x64`**.
3. From the menu bar, click **Build** -> **Rebuild Solution**.
4. The output `.exe` will be generated in `GSMCode.Pro DataTool\bin\Release\GSMCode.pro_AIO.exe`.

---

## Step 4: Tool Distribution & Dependencies

When releasing the tool to your customers, make sure the following files and folders are placed in the same directory:

```
YourToolRelease/
├── GSMCode.pro_AIO.exe         # The main compiled executable
├── x64/                        # Native tools & drivers directory (irecovery, gaster, picotool, usbaapl)
├── dlls/                       # Any unmerged native dependencies
└── Assets/                     # Optional branding assets
```

> **Note:** The `x64` folder is essential for hardware communication (DFU, Recovery, UsbLiter8 Ramdisk, and Apple Driver repair). Always distribute it alongside the `.exe`.

---

## Step 5: Verification Checklist

- [ ] Uploaded `ServerData` to web server.
- [ ] Verified server HTTPS is active and working.
- [ ] Tested `CheckSN.php?service=1&serial=TEST` in browser (returns `AUTHORIZED` or `UNAUTHORIZED`).
- [ ] Tested `version.php` in browser (returns version number).
- [ ] Updated domain URLs in C# code.
- [ ] Rebuilt solution in Release mode (0 Errors).
- [ ] Tested opening the tool and connecting an iOS device.
