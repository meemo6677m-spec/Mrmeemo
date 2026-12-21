using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AltoHttp.NativeMessages;
using log4net;

namespace GCPro
{
    internal static class Program
    {
        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);

        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public static DownloadMessage MSG = null;
        private static Mutex _mtx;

        [STAThread]
        static void Main()
        {
            try { SetProcessDPIAware(); } catch { }

            AppDomain.CurrentDomain.UnhandledException += GlobalUnhandledExceptionHandler;
            AppDomain.CurrentDomain.AssemblyResolve    += AssemblyResolveFallback;
            Application.ThreadException                += GlobalThreadExceptionHandler;
            TaskScheduler.UnobservedTaskException      += (s, e) => { try { e.SetObserved(); } catch { } };

            try
            {
                ServicePointManager.Expect100Continue      = false;
                ServicePointManager.SecurityProtocol       = SecurityProtocolType.Tls12 | (SecurityProtocolType)3072;
                ServicePointManager.DefaultConnectionLimit = 64;
                ServicePointManager.UseNagleAlgorithm      = false;
                ServicePointManager.CheckCertificateRevocationList = false;
            }
            catch { }

            try
            {
                using (var p = Process.GetCurrentProcess())
                    p.PriorityClass = ProcessPriorityClass.AboveNormal;
            }
            catch { }

            try { GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency; } catch { }

            try
            {
                int workers, iops;
                ThreadPool.GetMinThreads(out workers, out iops);
                ThreadPool.SetMinThreads(Math.Max(workers, Environment.ProcessorCount * 2),
                                         Math.Max(iops,    Environment.ProcessorCount * 2));
            }
            catch { }

            try { log4net.Config.XmlConfigurator.Configure(); } catch { }
            try { log.Info("GSMCODE.PRO started"); } catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                CrashDump("MainRun", ex);
                try { MessageBox.Show("Startup failed:\n" + ex.Message, "GSMCODE.PRO", MessageBoxButtons.OK, MessageBoxIcon.Error); } catch { }
            }
        }

        private static Assembly AssemblyResolveFallback(object sender, ResolveEventArgs args)
        {
            try
            {
                string name = new AssemblyName(args.Name).Name + ".dll";
                foreach (var root in new[] { AppDomain.CurrentDomain.BaseDirectory, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dlls") })
                {
                    if (!Directory.Exists(root)) continue;
                    string p = Path.Combine(root, name);
                    if (File.Exists(p)) return Assembly.LoadFrom(p);
                }
            }
            catch { }
            return null;
        }

        private static void GlobalUnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            if (ex != null) { try { log.Error(ex.Message + "\n" + ex.StackTrace); } catch { } CrashDump("Unhandled", ex); }
        }

        private static void GlobalThreadExceptionHandler(object sender, ThreadExceptionEventArgs e)
        {
            try { log.Error(e.Exception.Message + "\n" + e.Exception.StackTrace); } catch { }
            CrashDump("Thread", e.Exception);
        }

        private static void CrashDump(string src, Exception ex)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GCPro_PRO");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "crash.log"),
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{src}]\r\n{ex}\r\n=====\r\n");
            }
            catch { }
        }
    }
}
