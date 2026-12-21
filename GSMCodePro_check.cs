using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Diagnostics;

namespace GCPro
{
    public class checker
    {
        public static string APIBaseURL  => CheckUrl + "?service=1&serial=";
        public static string APIBaseURL2 => APIBaseURL;
        public static string A12Api      => APIBaseURL;
        public static string A5Api       => APIBaseURL;
        public static string CheckUrl    => GCPro.ServerConfig.CheckUrl;
        public static string ResellersUrl => GCPro.ServerConfig.ResellersUrl;

        /// <summary>Reason of the last failed authorization check (null when the last check succeeded).</summary>
        public static string LastFailureReason { get; private set; }

        private static readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        public static void OpenResellers()
        {
            if (!GCPro.ServerConfig.IsConfigured) return;
            try
            {
                Process.Start(ResellersUrl);
            }
            catch { }
        }

        public static async Task<bool> IsAuthorizedAsync(string serial, int serviceId = 1)
        {
            LastFailureReason = null;
            if (!GCPro.ServerConfig.IsConfigured)
            {
                LastFailureReason = GCPro.ServerConfig.NotConfiguredMessage;
                return false;
            }

            if (string.IsNullOrWhiteSpace(serial) || serial.Trim() == "NA" || serial.Trim() == "-")
                return false;

            string s = serial.Trim();
            if (await QueryServerAsync(s, serviceId).ConfigureAwait(false))
                return true;

            // If starts with 0x / 0X, try without prefix
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && s.Length > 2)
            {
                string without0x = s.Substring(2);
                if (await QueryServerAsync(without0x, serviceId).ConfigureAwait(false))
                    return true;
            }
            else
            {
                // Try with 0x prefix
                string with0x = "0x" + s;
                if (await QueryServerAsync(with0x, serviceId).ConfigureAwait(false))
                    return true;
            }

            return false;
        }

        private static async Task<bool> QueryServerAsync(string sn, int serviceId)
        {
            try
            {
                string url = $"{CheckUrl}?service={serviceId}&serial={Uri.EscapeDataString(sn)}";
                var response = await _httpClient.GetStringAsync(url).ConfigureAwait(false);
                string trimmed = (response ?? string.Empty).Trim();
                return string.Equals(trimmed, "AUTHORIZED", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsAuthorized(string serial, int serviceId = 1)
        {
            if (string.IsNullOrWhiteSpace(serial) || serial.Trim() == "NA" || serial.Trim() == "-")
                return false;

            try
            {
                var task = Task.Run(() => IsAuthorizedAsync(serial, serviceId));
                task.Wait(10000);
                return task.IsCompleted && !task.IsFaulted && task.Result;
            }
            catch
            {
                return false;
            }
        }

        public bool checkpasscode(string sn)            => IsAuthorized(sn, 1);
        public bool checkA12(string sn, string product) => IsAuthorized(sn, 1);
        public bool checkA5(string sn, string product)  => IsAuthorized(sn, 1);
        public bool checkhello(string sn)               => IsAuthorized(sn, 1);
        public bool checkaccount(string sn)             => IsAuthorized(sn, 1);
        public bool checkgsm(string sn)                 => IsAuthorized(sn, 1);
        public bool checkmeid(string sn)                => IsAuthorized(sn, 1);
        public bool check_acc(string sn)                => IsAuthorized(sn, 1);
        public bool check_pass(string sn)               => IsAuthorized(sn, 1);
        public bool checkBroken(string sn)              => IsAuthorized(sn, 1);
        public bool checkMDM(string sn)                 => IsAuthorized(sn, 1);
    }
}
