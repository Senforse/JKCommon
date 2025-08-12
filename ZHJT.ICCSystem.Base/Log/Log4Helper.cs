using log4net.Config;
using log4net;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
namespace ZHJT.ICCSystem.Base.Log
{
    public class Log4Helper
    {
        private static readonly ILog LogInfo;

        private static readonly ILog LogError;

        private static readonly ILog LogDebug;

        private static readonly ILog LogHttp;

        private static readonly Timer ClearTimer;

        static Log4Helper()
        {
            Register();
            LogInfo = LogManager.GetLogger("LogInfo");
            LogError = LogManager.GetLogger("LogError");
            LogDebug = LogManager.GetLogger("LogDebug");
            LogHttp = LogManager.GetLogger("LogHttp");
            ClearOverdueLogs();
            ClearTimer = new Timer(86400000.0);
            ClearTimer.Elapsed += delegate
            {
                ClearOverdueLogs();
            };
            ClearTimer.Start();
        }

        public static void Error(string errorMsg, Exception ex = null)
        {
            if (ex != null)
            {
                LogError.Error(errorMsg, ex);
            }
            else
            {
                LogError.Error(errorMsg);
            }
        }

        public static void Info(string format, params object[] args)
        {
            if (args != null && args.Length != 0)
            {
                LogInfo.Info(string.Format(format, args));
            }
            else
            {
                LogInfo.Info(format);
            }
        }

        public static void Debug(string format, params object[] args)
        {
            if (args != null && args.Length != 0)
            {
                LogDebug.Debug(string.Format(format, args));
            }
            else
            {
                LogDebug.Debug(format);
            }
        }

        public static void Http(string info)
        {
            LogHttp.Info(info);
        }

        private static void ClearOverdueLogs()
        {
            Console.WriteLine("ClearOverdueLogs");
            ClearOneLog("Error");
            ClearOneLog("Info");
            ClearOneLog("Debug");
            ClearOneLog("Http");
        }

        private static void ClearOneLog(string logName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log", logName);
            if (!Directory.Exists(path))
            {
                return;
            }
            string[] directories = Directory.GetDirectories(path);
            foreach (string path2 in directories)
            {
                if (DateTime.ParseExact(Path.GetFileName(path2), "yyyyMM", CultureInfo.InvariantCulture) < DateTime.Now.AddMonths(-2))
                {
                    new DirectoryInfo(path2).Delete(recursive: true);
                }
            }
        }

        public static void Stop()
        {
            ClearTimer.Stop();
        }

        public static void Register()
        {
            XmlConfigurator.ConfigureAndWatch(new FileInfo(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar+"log4net.config"));
        }
    }

}
