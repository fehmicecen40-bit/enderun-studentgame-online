using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace YaprakSarmaWindows
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameWindow());
        }
    }

    internal sealed class GameWindow : Form
    {
        private const string HostName = "yaprak-sarma.local";
        private readonly WebView2 browser;

        internal GameWindow()
        {
            Text = "Yaprak Sarma Savunması";
            Width = 1280;
            Height = 820;
            MinimumSize = new System.Drawing.Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            browser = new WebView2();
            browser.Dock = DockStyle.Fill;
            Controls.Add(browser);
            Shown += InitializeBrowser;
        }

        private async void InitializeBrowser(object sender, EventArgs e)
        {
            try
            {
                await browser.EnsureCoreWebView2Async((CoreWebView2Environment)null);

                CoreWebView2 core = browser.CoreWebView2;
                string gameDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Game");
                core.SetVirtualHostNameToFolderMapping(
                    HostName,
                    gameDirectory,
                    CoreWebView2HostResourceAccessKind.Allow);
                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.NavigationStarting += RestrictNavigation;
                core.NavigationCompleted += LogNavigation;
                core.ProcessFailed += LogProcessFailure;
                core.Navigate("https://" + HostName + "/index.html");
            }
            catch (Exception exception)
            {
                WriteLog(exception.ToString());
                DialogResult result = MessageBox.Show(
                    "Oyun penceresi başlatılamadı. Microsoft Edge WebView2 Runtime kurulu olmalı.\r\n\r\n" +
                    "WebView2 kurulum sayfası açılsın mı?",
                    "Yaprak Sarma Savunması",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    Process.Start("https://developer.microsoft.com/microsoft-edge/webview2/");
                }

                Close();
            }
        }

        private void RestrictNavigation(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            if (!e.Uri.StartsWith("https://" + HostName + "/", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
            }
        }

        private async void LogNavigation(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (!e.IsSuccess)
            {
                WriteLog("Game page navigation failed: " + e.WebErrorStatus);
                return;
            }

            await Task.Delay(1000);
            string gameState = await browser.CoreWebView2.ExecuteScriptAsync(
                "JSON.stringify({title:document.title,canvas:!!document.querySelector('#game canvas'),gate:!!document.querySelector('#access-gate')})");
            WriteLog("Game page loaded: " + gameState);
        }

        private void LogProcessFailure(object sender, CoreWebView2ProcessFailedEventArgs e)
        {
            WriteLog("WebView2 process failed: " + e.ProcessFailedKind);
        }

        private static void WriteLog(string message)
        {
            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "YaprakSarmaSavunmasi");
                Directory.CreateDirectory(directory);
                File.AppendAllText(
                    Path.Combine(directory, "desktop-app.log"),
                    DateTime.UtcNow.ToString("o") + " " + message + Environment.NewLine);
            }
            catch (IOException exception)
            {
                Trace.WriteLine(exception.ToString());
            }
            catch (UnauthorizedAccessException exception)
            {
                Trace.WriteLine(exception.ToString());
            }
        }
    }
}
