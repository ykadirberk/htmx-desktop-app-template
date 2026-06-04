using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

namespace htmx_desktop_app_template
{
    public partial class App : Application
    {
        private WebApplication? _webApiApp;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Safely boot the web server on a background thread
            Task.Run(async () =>
            {
                try
                {
                    var builder = WebApplication.CreateBuilder(e.Args);
                    builder.WebHost.UseUrls("http://localhost:5050");
                    _webApiApp = builder.Build();

                    IFileProvider fileProvider;
#if DEBUG
                    string currentDir = AppContext.BaseDirectory;
                    var dirInfo = new DirectoryInfo(currentDir);
                    while (dirInfo != null && dirInfo.GetFiles("*.csproj").Length == 0)
                    {
                        dirInfo = dirInfo.Parent;
                    }
                    string sourceWwwroot = Path.Combine(dirInfo!.FullName, "wwwroot");
                    fileProvider = new PhysicalFileProvider(sourceWwwroot);
#else
                    fileProvider = new ManifestEmbeddedFileProvider(Assembly.GetExecutingAssembly(), "wwwroot");
#endif

                    _webApiApp.UseDefaultFiles(new DefaultFilesOptions { FileProvider = fileProvider });
                    _webApiApp.UseStaticFiles(new StaticFileOptions { FileProvider = fileProvider });

                    _webApiApp.MapGet("/htmx/system-info", () =>
                    {
                        string htmlFragment = $"""
                            <div style="background: #111; padding: 15px; border-radius: 6px; margin-top: 15px; border-left: 4px solid #60CDFF;">
                                <p style="margin-bottom: 5px;">💻 <strong>Machine:</strong> {Environment.MachineName}</p>
                                <p style="margin-bottom: 5px;">🧠 <strong>Memory:</strong> {GC.GetTotalMemory(true) / 1024} KB</p>
                                <p style="margin: 0;">⏱️ <strong>Time:</strong> {DateTime.Now:T}</p>
                            </div>
                            """;
                        return Results.Content(htmlFragment, "text/html", System.Text.Encoding.UTF8);
                    });

                    await _webApiApp.StartAsync();
                }
                catch (Exception ex)
                {
                    string crashLogPath = Path.Combine(AppContext.BaseDirectory, "CRASH_LOG.txt");
                    File.WriteAllText(crashLogPath, "BACKGROUND CRASH:\n" + ex.ToString());
                }
            });
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_webApiApp != null)
            {
                await _webApiApp.StopAsync();
            }
            base.OnExit(e);
        }
    }
}