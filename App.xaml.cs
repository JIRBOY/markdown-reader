using System.Windows;

namespace MarkdownReader
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // 创建主窗口
            var window = new MainWindow();
            
            // 处理命令行参数（文件路径）
            if (e.Args.Length > 0)
            {
                var filePath = e.Args[0];
                if (System.IO.File.Exists(filePath))
                {
                    // 延迟加载文件，确保窗口已完全初始化
                    window.Loaded += (s, args) =>
                    {
                        window.LoadFile(filePath);
                    };
                }
            }
            
            // 显示窗口
            window.Show();
        }
    }
}
