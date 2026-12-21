using System;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;

namespace GCPro
{
    /// <summary>
    /// Single source of truth for every server endpoint used by the tool.
    ///
    /// Values are read from "server.json" placed next to the executable:
    ///
    /// {
    ///   "baseUrl": "https://example.com/",
    ///   "helloUrl": ""
    /// }
    ///
    /// - baseUrl : root URL of your server. Trailing slash is added automatically.
    /// - helloUrl: optional override for the Hello ticket endpoint. When empty it defaults
    ///             to "{baseUrl}A12A13/hello-nochange/".
    ///
    /// While baseUrl is empty or still contains the "your-domain.com" placeholder the tool
    /// reports that the server is not configured instead of calling a placeholder host.
    /// </summary>
    public static class ServerConfig
    {
        public const string ConfigFileName = "server.json";
        public const string PlaceholderHost = "your-domain.com";
        public const string DefaultBaseUrl = "https://" + PlaceholderHost + "/";

        private static readonly object SyncRoot = new object();

        /// <summary>Full path of the configuration file next to the executable.</summary>
        public static string ConfigPath { get; private set; }
        /// <summary>Normalised server root URL (always ends with '/').</summary>
        public static string BaseUrl { get; private set; }
        /// <summary>Optional override for the Hello ticket endpoint (always ends with '/').</summary>
        public static string HelloUrlOverride { get; private set; }
        /// <summary>Non-null when server.json exists but could not be parsed.</summary>
        public static string LoadError { get; private set; }
        public static bool ConfigFileFound { get; private set; }
        /// <summary>True when baseUrl is a real server address (not the placeholder).</summary>
        public static bool IsConfigured { get; private set; }

        static ServerConfig()
        {
            Load();
        }

        /// <summary>Re-reads server.json (useful for tests or after editing the file).</summary>
        public static void Reload()
        {
            lock (SyncRoot)
            {
                Load();
            }
        }

        private static void Load()
        {
            ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
            ConfigFileFound = false;
            LoadError = null;

            string rawBaseUrl = null;
            string rawHelloUrl = null;

            try
            {
                if (File.Exists(ConfigPath))
                {
                    ConfigFileFound = true;
                    string text = File.ReadAllText(ConfigPath, Encoding.UTF8);
                    JObject json = string.IsNullOrWhiteSpace(text) ? new JObject() : JObject.Parse(text);
                    rawBaseUrl = (string)json["baseUrl"];
                    rawHelloUrl = (string)json["helloUrl"];
                }
            }
            catch (Exception ex)
            {
                LoadError = "Could not read " + ConfigFileName + ": " + ex.Message;
            }

            BaseUrl = NormalizeUrl(rawBaseUrl);
            if (string.IsNullOrEmpty(BaseUrl)) BaseUrl = DefaultBaseUrl;
            HelloUrlOverride = NormalizeUrl(rawHelloUrl);
            IsConfigured = IsUsableServerUrl(BaseUrl);
        }

        private static string NormalizeUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            string url = value.Trim();
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }
            if (!url.EndsWith("/", StringComparison.Ordinal)) url += "/";
            return url;
        }

        private static bool IsUsableServerUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            if (url.IndexOf(PlaceholderHost, StringComparison.OrdinalIgnoreCase) >= 0) return false;
            Uri uri;
            return Uri.TryCreate(url, UriKind.Absolute, out uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
                   !string.IsNullOrEmpty(uri.Host);
        }

        /// <summary>Site root without trailing slash (for browser links / display).</summary>
        public static string SiteUrl => BaseUrl.TrimEnd('/');

        /// <summary>Host name shown in the UI; falls back to the placeholder when not configured.</summary>
        public static string DisplayHost
        {
            get
            {
                Uri uri;
                if (Uri.TryCreate(BaseUrl, UriKind.Absolute, out uri) && !string.IsNullOrEmpty(uri.Host))
                    return uri.Host;
                return PlaceholderHost;
            }
        }

        /// <summary>True while baseUrl still points to the placeholder host.</summary>
        public static bool IsPlaceholder
        {
            get { return BaseUrl.IndexOf(PlaceholderHost, StringComparison.OrdinalIgnoreCase) >= 0; }
        }

        /// <summary>User-facing explanation used whenever server access is attempted without configuration.</summary>
        public static string NotConfiguredMessage
        {
            get
            {
                string msg = "Server is not configured. Edit " + ConfigFileName + " next to the tool and set \"baseUrl\" to your server address.";
                if (!string.IsNullOrEmpty(LoadError)) msg += " (" + LoadError + ")";
                return msg;
            }
        }

        // ----- Endpoints derived from baseUrl -----

        /// <summary>Base for the A12/A13 engine (AIO_UsbLiter8 folder on the server).</summary>
        public static string ModernBase => BaseUrl + "AIO_UsbLiter8/";

        /// <summary>Base for the legacy A5-A11 links on the server.</summary>
        public static string LegacyBypassBase => BaseUrl + "AIO_A5_A19/bypass/";

        /// <summary>Hello ticket endpoint (override or "{baseUrl}A12A13/hello-nochange/").</summary>
        public static string HelloUrl => !string.IsNullOrEmpty(HelloUrlOverride)
            ? HelloUrlOverride
            : BaseUrl + "A12A13/hello-nochange/";

        /// <summary>Authorization check endpoint (CheckSN.php).</summary>
        public static string CheckUrl => BaseUrl + "CheckSN.php";

        public static string WinRa1nUrl => BaseUrl + "WinRa1n2.1.zip";
        public static string VersionUrl => BaseUrl + "version.php";
        public static string DeviceImageBaseUrl => BaseUrl + "other/images.php?";
        public static string PurpleUrl => BaseUrl + "Datatool/bypassNew/purple/";
        public static string ResellersUrl => SiteUrl + "/#resellers";
        public static string ToolsUrl => SiteUrl + "/tools";
        public static string UnlimitedUrl => SiteUrl + "/unlimited";

        public static string PlistUrl(string langCode)
        {
            return string.IsNullOrEmpty(langCode)
                ? SiteUrl + "/plist"
                : SiteUrl + "/plist?lang=" + Uri.EscapeDataString(langCode);
        }

        public static string SupportUrl(string langCode)
        {
            return string.IsNullOrEmpty(langCode)
                ? SiteUrl + "/support"
                : SiteUrl + "/support?lang=" + Uri.EscapeDataString(langCode);
        }
    }
}
