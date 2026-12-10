using System;
using System.IO;
using System.Threading;
using System.Windows;

namespace LqikeTodo
{
    public partial class App : Application
    {
        // 单实例：两次双击会起两个进程 -> 同一批 inbox 操作执行两遍、互相覆盖数据
        static Mutex _mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "LqikeTodo_SingleInstance_v1", out bool isNew);
            if (!isNew)
            {
                // 静默退出就好：挂件本来就在屏幕上（可能收成了细条）
                try
                {
                    var dir = Path.Combine(AppContext.BaseDirectory, "data");
                    Directory.CreateDirectory(dir);
                    File.AppendAllText(Path.Combine(dir, "app.log"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  [单实例] 已在运行，本次启动退出" + Environment.NewLine);
                }
                catch { }
                Shutdown();
                return;
            }
            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try { _mutex?.ReleaseMutex(); } catch { }
            try { _mutex?.Dispose(); } catch { }
            base.OnExit(e);
        }
    }
}