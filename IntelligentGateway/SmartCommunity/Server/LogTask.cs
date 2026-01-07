using System.Diagnostics;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Services;
using IntelligentGateway.Services.Panel;
using IntelligentGateway.SmartCommunity.BUS;
using IntelligentGateway.Tools;

namespace IntelligentGateway.SmartCommunity.Server
{
    public class LogTask
    {
        public static bool StartDeleteLog()
        {
            DeleteLog();
            return true;
        }

        public static void DeleteLog()
        {
            Task t = Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    ClearLog();
                    Task.Delay(10000).Wait();
                }
            });
        }

        public static void ClearLog()
        {
            try
            {
                
                int day = AppSettingsHelper.Configuration["LogSave"]==null?-7:Convert.ToInt32(AppSettingsHelper.Configuration["LogSave"]) * -1;
                //string logPath = AppDomain.CurrentDomain.BaseDirectory + "wwwroot/Log";
                //string logPath_2 = AppDomain.CurrentDomain.BaseDirectory + "wwwroot/TestLog/Network";
                //string logPath_3 = AppDomain.CurrentDomain.BaseDirectory + "wwwroot/TestLog/Serial";
                string logPath_4 = AppDomain.CurrentDomain.BaseDirectory + "logs";
               // DeleteFile(day, logPath);
                //DeleteFile(day, logPath_2);
                //DeleteFile(day, logPath_3);
                DeleteLog(day, logPath_4);
            }
            catch (Exception e)
            {
                Log.Debug(e.ToString());
            }
        }

        public static void DeleteFile(int day, string logPath)
        {
            try
            {
                if (!Directory.Exists(logPath))
                {
                    return;
                }
                DirectoryInfo folder_base = new DirectoryInfo(logPath);
                FileInfo[] files_base = folder_base.GetFiles("*.txt");  //获取.txt文件
                foreach (var file_txt in files_base)
                {
                    //获取文件创建时间
                    DateTime fileCreateTime = file_txt.CreationTime;
                    //获取当前时间
                    DateTime now = DateTime.Now.Date.AddDays(day);
                    if (fileCreateTime < now)
                    {
                        try
                        {
                            File.Delete(file_txt.FullName);
                            Log.Debug("删除日志" + file_txt.FullName);
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Debug("DeleteFile"+e.ToString());
            }
        }

        public static void DeleteLog(int day, string logPath)
        {
            try
            {
                if (!Directory.Exists(logPath))
                {
                    return;
                }
                DirectoryInfo folder_base = new DirectoryInfo(logPath);
                FileInfo[] files_base = folder_base.GetFiles("*.log");  //获取.txt文件
                foreach (var file_txt in files_base)
                {
                    //获取文件创建时间
                    DateTime fileCreateTime = file_txt.CreationTime;
                    //获取当前时间
                    DateTime now = DateTime.Now.Date.AddDays(day);
                    if (fileCreateTime < now)
                    {
                        try
                        {
                            File.Delete(file_txt.FullName);
                            Log.Debug("删除日志" + file_txt.FullName);
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Debug("DeleteLog"+e.ToString());
            }
        }

        public static void RunCommand(string command)
        {
            Process.Start("sudo", command);
        }
    }
}
