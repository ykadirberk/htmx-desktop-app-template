using System;
using System.IO;
using System.Windows;

namespace htmx_desktop_app_template
{
    public partial class MainWindow : Window
    {
#if DEBUG
        private FileSystemWatcher? _watcher;
        private DateTime _lastReload = DateTime.MinValue;
#endif

        public MainWindow()
        {
            InitializeComponent();
            LoadWebViewAsync(); // Back in the constructor!
        }

        private async void LoadWebViewAsync()
        {
            await MyWebView.EnsureCoreWebView2Async(null);
            MyWebView.Source = new Uri("http://localhost:5050/");

#if DEBUG
            SetupLiveReload();
#endif
        }

#if DEBUG
        private void SetupLiveReload()
        {
            string currentDir = AppContext.BaseDirectory;
            var dirInfo = new DirectoryInfo(currentDir);
            while (dirInfo != null && dirInfo.GetFiles("*.csproj").Length == 0)
            {
                dirInfo = dirInfo.Parent;
            }

            string wwwrootPath = Path.Combine(dirInfo!.FullName, "wwwroot");

            if (Directory.Exists(wwwrootPath))
            {
                _watcher = new FileSystemWatcher(wwwrootPath)
                {
                    IncludeSubdirectories = true,
                    EnableRaisingEvents = true,
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName
                };

                _watcher.Changed += OnFileChanged;
                _watcher.Created += OnFileChanged;
                _watcher.Deleted += OnFileChanged;
                _watcher.Renamed += OnFileChanged;
            }
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            if ((DateTime.Now - _lastReload).TotalMilliseconds < 500) return;
            _lastReload = DateTime.Now;

            Application.Current.Dispatcher.Invoke(() =>
            {
                if (MyWebView.CoreWebView2 != null)
                {
                    MyWebView.CoreWebView2.Reload();
                }
            });
        }
#endif
    }
}