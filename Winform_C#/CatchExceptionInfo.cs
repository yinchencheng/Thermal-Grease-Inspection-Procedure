using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CatchExceptions
{
    public class CatchExceptionInfo
    {
        public static void Catch()
        {
            //主线程异常
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(HandleThreadException);
            //Task异常 
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
            //Thread异常
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(HandleUIException);
        }
        private static void HandleUIException(object sender, UnhandledExceptionEventArgs e)
        {
            WriteLog(e.ExceptionObject.ToString());
        }

        private static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            WriteLog(e.Exception.ToString());
        }
        private static void HandleThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            WriteLog(e.Exception.ToString());
        }


        private static readonly object _lockObject = new object();
        public static void WriteLog(string Log)
        {
            string path = Application.StartupPath + "\\异常报警日志.txt";
            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(path, DateTime.Now.ToString() + "软件运行异常\r\n" + Log + "\r\n");
                }
                catch (Exception ex)
                {
                }
            }
        }
    }
}
