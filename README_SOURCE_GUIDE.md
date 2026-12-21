# Apple AIO Bypass Tool - Full Source Code & Architecture Guide

Welcome to the complete source code package for the **Apple AIO Bypass & Ramdisk Tool**. This guide provides an in-depth explanation of the solution architecture, backend API integration, build instructions, and customization steps for the new owner/developer.

---

## 1. Solution Overview & Tech Stack

| Component | Technology / Framework |
| :--- | :--- |
| **Target Runtime** | .NET Framework 4.8 (C# 8.0+) |
| **UI Framework** | Windows Forms (WinForms) + Guna.UI2 WinForms Controls |
| **Architecture** | x86 / AnyCPU with native x64 binary execution wrappers |
| **Device Layer** | LibiMobileDevice, iRecovery, usbliter8, picotool, gaster, libusb |
| **Network & APIs** | Modern `HttpClient`, `HttpWebRequest` with TLS 1.2/1.3 |
| **Threading** | Async/Await, Task Parallel Library (TPL), BackgroundWorker |

---

## 2. Project Directory Structure

```
├── Form1.cs / Form1.Designer.cs        # Main Application Interface & Workflow Orchestration
├── Program.cs                         # Application entry point, DPI awareness & exception handling
├── GCPro.csproj                       # Visual Studio Project configuration & NuGet dependencies
│
├── GSMCodePro_check.cs                # Serial authorization & backend registration verification
├── Purple.cs                          # Purple Diagnostics Mode & SysCFG Read/Write engine
├── GSMCodePro_DriverService.cs        # Apple USB & DFU driver monitoring
├── GlassHelper.cs / DropShadow.cs     # Modern UI glassmorphism & visual styling
│
├── A12Tool/                           # A12+ specific file & backup services
│   ├── DeviceFileManager.cs          # MobileGestalt, AFC & file system access
│   ├── BackupGUID.cs                 # Account & activation ticket backup routines
│   ├── TelegramNotifier.cs           # Telegram logging & analytics dispatcher
│   └── CustomMessageBox.cs           # Modern styled dark-mode dialogs
│
└── Platforms/Apple/                   # Advanced Apple Engine Modules
    ├── GC_LocalizationManager.cs      # Multi-language localization (EN, AR, ZH, ES, FR, TR, RU, PT)
    └── Ramdisk_A12A13/                # A12/A13 Ramdisk & Hello Engine
        ├── GCRamdiskA12A13_Files.cs   # Centralized server URLs & tool directory configurations
        ├── GC_Form1.cs                # Core bridge configuration & Win32 redirection helpers
        ├── GC_BootService.cs          # Multi-stage PWN & Ramdisk boot sequence
        ├── GC_SshService.cs           # Native SSH & SCP execution over local USB tunnel (iproxy)
        ├── GC_HelloNoChange.cs        # Hello screen bypass & activation injection
        ├── GC_DriverFixer.cs          # Automated Windows driver installer (usbaapl64, CDC Serial)
        ├── GC_DeviceImageService.cs   # Async device rendering & model image downloader
        └── Boot/                      # Specialized boot patchers & Gestalt generators
            ├── GC_BootLogoPatcher.cs
            ├── GC_ChangeSerialService.cs
            ├── GC_HelloActGestaltService.cs
            └── GC_SkipSetupService.cs
```

---

## 3. Server Endpoints & API Integration

All server URLs are defined in one place: **`server.json`** next to `GSMCode.pro_AIO.exe` (template: `GSMCode.Pro DataTool\server.json`). `GCPro.ServerConfig` (`ServerConfig.cs`) loads it at startup and derives every endpoint; no code changes are needed to switch servers.

```json
{
  "baseUrl": "https://your-domain.com/",
  "helloUrl": ""
}
```

* `baseUrl` – server root (trailing `/` optional). While it is empty or still contains `your-domain.com`, the tool treats the server as **not configured** and logs `Server is not configured...`.
* `helloUrl` – optional override for the Hello ticket endpoint; empty = `{baseUrl}A12A13/hello-nochange/`.

### Endpoints derived from `baseUrl`
| Constant / endpoint | Value |
| :--- | :--- |
| `ServerBase` (`GCRamdiskA12A13_Files.cs`) | `{baseUrl}AIO_UsbLiter8/` |
| `RamdiskUrl` / `PasscodeUrl` | `{baseUrl}AIO_UsbLiter8/ramdisk/index.php`, `.../backup/` |
| `HelloUrl` | `{baseUrl}A12A13/hello-nochange/` (or `helloUrl`) |
| `CheckUrl` (`GSMCodePro_check.cs`) | `{baseUrl}CheckSN.php` |
| `VersionUrl` (`Form1.cs`) | `{baseUrl}version.php` |
| Legacy links (`Form1.cs` `#region LINKS`) | `{baseUrl}AIO_A5_A19/bypass/...` |
| `Purplelink` (`Purple.cs`) | `{baseUrl}Datatool/bypassNew/purple/` |
| Device images (`GC_DeviceImageService.cs`) | `{baseUrl}other/images.php?` |

### Serial Verification API (`CheckSN.php`)
- **Request:** `GET {baseUrl}CheckSN.php?service=1&serial=F2LXXXXX`
- **Response:** plain text `AUTHORIZED` (no extra spaces/HTML) or `UNAUTHORIZED`.

### Hello Ticket Endpoint
The tool sends signed JSON (`gcPro-Timestamp`, `gcPro-Nonce`, `gcPro-Signature` headers) to `{HelloUrl}index.php`. The server-side backend for this endpoint is **not** included in this repository.

---

## 4. Build & Compilation Instructions

### Prerequisites
1. **Option A – .NET SDK 8+ (CLI, no Visual Studio required):** `dotnet build` works out of the box because the project references `Microsoft.NETFramework.ReferenceAssemblies` for the .NET Framework 4.8 reference assemblies.
2. **Option B – Visual Studio 2022:** `.NET desktop development` workload with the `.NET Framework 4.8 targeting pack`.
3. **NuGet Packages:** already restored in the `packages\` folder (Guna.UI2.WinForms, AltoHttp, log4net, Newtonsoft.Json, Ionic.Zip, SSH.NET, etc.) plus `System.Resources.Extensions` used for compiling the `.resx` files.

### Build Steps (CLI)
```powershell
cd "GSMCode.Pro DataTool"
dotnet build GCPro.csproj -c Release -p:Platform=x64
```
Output: `bin\Release\GSMCode.pro_AIO.exe` and `bin\Release\server.json` (plus the `x64\` runtime folder next to it).

### Build Steps (Visual Studio)
1. Open `GCPro.sln` inside `GSMCode.Pro DataTool` in Visual Studio 2022.
2. Select Configuration: `Release` | Platform: `x64`.
3. Click **Build** -> **Build Solution** (or press `Ctrl+Shift+B`).
4. The compiled executable will be generated at `bin\Release\GSMCode.pro_AIO.exe`.

---

## 5. Rebranding & Customization

### Changing Branding & Metadata
1. **Assembly Information (`Properties\AssemblyInfo.cs`):**
   - Update `AssemblyTitle`, `AssemblyProduct`, `AssemblyCompany`, and `AssemblyCopyright`.
2. **Application Icon & Logos:**
   - Replace icon in Project Properties -> Application -> Icon.
   - Update logos in `Assets/` and `Properties\Resources.resx`.
3. **Localization Strings (`Platforms\Apple\GC_LocalizationManager.cs`):**
   - You can customize UI text, status logs, and success messages across 8 supported languages.

---

## 6. Architecture & Core Workflow

```mermaid
flowchart TD
    A[Device Connected in DFU / Recovery / Normal] --> B[AppleDeviceManager / LibiMobileDevice]
    B --> C{Select Operation}
    C -->|A12+ Ramdisk Boot| D[GC_BootService: usbliter8 / gaster / picotool]
    D --> E[Boot Custom Ramdisk Kernel & FS]
    E --> F[Establish SSH Tunnel via iproxy:2222]
    F --> G[GC_HelloNoChange / BackupGUID / Tickets Restore]
    G --> H[Finalize & Reboot Device]
    
    C -->|Purple Mode Diagnostics| I[Purple.cs: Checkm8 / Diag Boot]
    I --> J[Open CDC Serial COM Port]
    J --> K[Read / Write SysCFG & Serial]
```

---

## 7. Support & Maintenance Notes
- Ensure all backend API responses use `trim()` to prevent trailing whitespace or newlines.
- Always use HTTPS endpoints with valid SSL certificates in production.
- Keep the `x64` native binaries folder alongside the executable for device driver and recovery communications.
