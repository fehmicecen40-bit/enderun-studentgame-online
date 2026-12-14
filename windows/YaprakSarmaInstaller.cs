using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YaprakSarmaWindows
{
    internal static class InstallerProgram
    {
        private const string ProductName = "Yaprak Sarma Savunmasi";
        private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\YaprakSarmaSavunmasi";

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 && String.Equals(args[0], "/uninstall", StringComparison.OrdinalIgnoreCase))
            {
                Uninstall();
                return;
            }

            Application.Run(new InstallerWindow());
        }

        private static string InstallDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs",
                    ProductName);
            }
        }

        private static bool HasWebView2Runtime()
        {
            string[] roots = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft", "EdgeWebView", "Application"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft", "EdgeWebView", "Application"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "EdgeWebView", "Application")
            };

            foreach (string root in roots)
            {
                if (!Directory.Exists(root))
                {
                    continue;
                }

                if (File.Exists(Path.Combine(root, "msedgewebview2.exe")))
                {
                    return true;
                }

                foreach (string versionDirectory in Directory.GetDirectories(root))
                {
                    if (File.Exists(Path.Combine(versionDirectory, "msedgewebview2.exe")))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static async Task InstallWebView2Runtime()
        {
            string bootstrapperPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".exe");
            try
            {
                using (Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream("MicrosoftEdgeWebView2Setup.exe"))
                {
                    if (source == null)
                    {
                        throw new InvalidOperationException("WebView2 kurulum dosyası pakette bulunamadı.");
                    }

                    using (FileStream destination = File.Create(bootstrapperPath))
                    {
                        await source.CopyToAsync(destination);
                    }
                }

                int exitCode = await Task.Run(delegate
                {
                    using (Process process = Process.Start(new ProcessStartInfo
                    {
                        FileName = bootstrapperPath,
                        Arguments = "/silent /install",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }))
                    {
                        process.WaitForExit();
                        return process.ExitCode;
                    }
                });

                if (exitCode != 0 && !HasWebView2Runtime())
                {
                    throw new InvalidOperationException("Microsoft Edge WebView2 Runtime kurulamadı. İnternet bağlantını kontrol edip yeniden dene.");
                }
            }
            finally
            {
                if (File.Exists(bootstrapperPath))
                {
                    File.Delete(bootstrapperPath);
                }
            }
        }

        private static void ExtractResource(string resourceName, string destinationPath)
        {
            using (Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (source == null)
                {
                    throw new InvalidOperationException("Kurulum dosyası pakette bulunamadı: " + resourceName);
                }

                string directory = Path.GetDirectoryName(destinationPath);
                Directory.CreateDirectory(directory);
                using (FileStream destination = File.Create(destinationPath))
                {
                    source.CopyTo(destination);
                }
            }
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string description)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
            {
                throw new InvalidOperationException("Windows kısayol bileşeni kullanılamıyor.");
            }

            object shell = Activator.CreateInstance(shellType);
            object shortcut = null;
            try
            {
                shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { shortcutPath });
                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { InstallDirectory });
                shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
                shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath + ",0" });
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, new object[0]);
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut))
                {
                    Marshal.ReleaseComObject(shortcut);
                }

                if (Marshal.IsComObject(shell))
                {
                    Marshal.ReleaseComObject(shell);
                }
            }
        }

        private static void RegisterUninstaller(string uninstallPath)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(UninstallKey))
            {
                key.SetValue("DisplayName", "Yaprak Sarma Savunması");
                key.SetValue("DisplayVersion", "1.0.0");
                key.SetValue("Publisher", "Enderun Student Game");
                key.SetValue("InstallLocation", InstallDirectory);
                key.SetValue("DisplayIcon", Path.Combine(InstallDirectory, "YaprakSarma.exe"));
                key.SetValue("UninstallString", "\"" + uninstallPath + "\" /uninstall");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }

        private static void Install()
        {
            Directory.CreateDirectory(InstallDirectory);

            string[] files = new string[]
            {
                "YaprakSarma.exe",
                "Microsoft.Web.WebView2.Core.dll",
                "Microsoft.Web.WebView2.WinForms.dll",
                "WebView2Loader.dll",
                "THIRD-PARTY-NOTICES.txt",
                "Game.index.html",
                "Game.three.module.js",
                "Game.favicon.svg"
            };

            foreach (string file in files)
            {
                string relativePath = file.StartsWith("Game.", StringComparison.Ordinal)
                    ? Path.Combine("Game", file.Substring(5))
                    : file;
                ExtractResource(file, Path.Combine(InstallDirectory, relativePath));
            }

            string uninstallPath = Path.Combine(InstallDirectory, "YaprakSarmaKaldir.exe");
            File.Copy(Application.ExecutablePath, uninstallPath, true);

            string programsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
            string shortcutDirectory = Path.Combine(programsDirectory, "Yaprak Sarma Savunması");
            Directory.CreateDirectory(shortcutDirectory);
            CreateShortcut(
                Path.Combine(shortcutDirectory, "Yaprak Sarma Savunması.lnk"),
                Path.Combine(InstallDirectory, "YaprakSarma.exe"),
                "Yaprak Sarma Savunması oyununu başlat");
            CreateShortcut(
                Path.Combine(shortcutDirectory, "Oyunu Kaldır.lnk"),
                uninstallPath,
                "Yaprak Sarma Savunması oyununu kaldır");
            RegisterUninstaller(uninstallPath);
        }

        private static void Uninstall()
        {
            DialogResult answer = MessageBox.Show(
                "Yaprak Sarma Savunması bilgisayarından kaldırılsın mı?",
                "Yaprak Sarma Savunması'nı kaldır",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            string shortcutDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "Yaprak Sarma Savunması");
            if (Directory.Exists(shortcutDirectory))
            {
                Directory.Delete(shortcutDirectory, true);
            }

            Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, false);

            string escapedPath = InstallDirectory.Replace("'", "''");
            string command = "Start-Sleep -Seconds 2; Remove-Item -LiteralPath '" + escapedPath + "' -Recurse -Force";
            Process.Start(new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -WindowStyle Hidden -Command \"" + command + "\"",
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        private sealed class InstallerWindow : Form
        {
            private readonly Label status;
            private readonly Button installButton;

            internal InstallerWindow()
            {
                Text = "Yaprak Sarma Savunması kurulumu";
                Width = 520;
                Height = 320;
                MinimumSize = new System.Drawing.Size(520, 320);
                MaximumSize = new System.Drawing.Size(520, 320);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                StartPosition = FormStartPosition.CenterScreen;
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                BackColor = System.Drawing.Color.FromArgb(21, 33, 25);
                ForeColor = System.Drawing.Color.FromArgb(244, 241, 232);

                Label title = new Label();
                title.Text = "Yaprak Sarma Savunması";
                title.Font = new System.Drawing.Font("Segoe UI", 19, System.Drawing.FontStyle.Bold);
                title.AutoSize = true;
                title.Location = new System.Drawing.Point(28, 27);
                Controls.Add(title);

                Label details = new Label();
                details.Text = "Ücretsiz Windows uygulamasını bilgisayarına kur.";
                details.Font = new System.Drawing.Font("Segoe UI", 10);
                details.AutoSize = true;
                details.Location = new System.Drawing.Point(31, 78);
                Controls.Add(details);

                status = new Label();
                status.Text = "Kurulum bu kullanıcı hesabına yapılır; yönetici izni gerekmez.";
                status.Font = new System.Drawing.Font("Segoe UI", 9);
                status.AutoSize = false;
                status.Width = 450;
                status.Height = 45;
                status.Location = new System.Drawing.Point(31, 112);
                Controls.Add(status);

                Button cancelButton = new Button();
                cancelButton.Text = "İptal";
                cancelButton.Width = 110;
                cancelButton.Height = 42;
                cancelButton.Location = new System.Drawing.Point(238, 204);
                cancelButton.Click += delegate { Close(); };
                Controls.Add(cancelButton);

                installButton = new Button();
                installButton.Text = "Kur";
                installButton.Width = 150;
                installButton.Height = 42;
                installButton.Location = new System.Drawing.Point(355, 204);
                installButton.BackColor = System.Drawing.Color.FromArgb(178, 216, 120);
                installButton.Click += InstallClicked;
                Controls.Add(installButton);
                AcceptButton = installButton;
                CancelButton = cancelButton;
            }

            private async void InstallClicked(object sender, EventArgs e)
            {
                installButton.Enabled = false;
                try
                {
                    if (!HasWebView2Runtime())
                    {
                        status.Text = "Microsoft Edge WebView2 Runtime kuruluyor...";
                        await InstallWebView2Runtime();
                    }

                    status.Text = "Oyun dosyaları kuruluyor...";
                    await Task.Run((Action)Install);

                    status.Text = "Kurulum tamamlandı. Oyun açılıyor...";
                    Process.Start(Path.Combine(InstallDirectory, "YaprakSarma.exe"));
                    Close();
                }
                catch (Exception exception)
                {
                    status.Text = "Kurulum tamamlanamadı.";
                    MessageBox.Show(
                        exception.Message,
                        "Kurulum hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    installButton.Enabled = true;
                }
            }
        }
    }
}
