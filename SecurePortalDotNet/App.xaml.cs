using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace SecurePortalDotNet
{
    public partial class App : Application
    {
        private VirtualDesktopManager? _desktopManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Just launch the main window normally
            MainWindow window = new MainWindow();
            window.Show();
        }

        private void LaunchSecureSession()
        {
            _desktopManager = new VirtualDesktopManager();
            
            try
            {
                if (_desktopManager.CreateSecureDesktop())
                {
                    // 1. Switch to Secure Desktop
                    _desktopManager.SwitchToSecureDesktop();

                    // 2. Run THIS executable on that desktop with --secure-mode
                    string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                    
                    // Handle dotnet wrapper logic (if running via 'dotnet run')
                    if (System.IO.Path.GetFileNameWithoutExtension(exePath).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
                    {
                         string dllPath = System.Reflection.Assembly.GetEntryAssembly()?.Location ?? "";
                         if (!string.IsNullOrEmpty(dllPath))
                         {
                             // We need to run "dotnet exec <dll> --secure-mode" 
                             // OR better: just run the .exe if it exists (which it should for a build)
                             
                             // Try to find the .exe equivalent
                             string appExe = System.IO.Path.ChangeExtension(dllPath, ".exe");
                             if (System.IO.File.Exists(appExe)) 
                             {
                                 exePath = appExe;
                                 _desktopManager.RunProcessOnSecureDesktop(exePath, "--secure-mode");
                             }
                             else
                             {
                                 // Fallback: This might fail if using 'dotnet run' logic completely,
                                 // but for a deployed app .exe fits best.
                                 // Let's try running the dll with dotnet.
                                 _desktopManager.RunProcessOnSecureDesktop(exePath, $"\"{dllPath}\" --secure-mode");
                             }
                         }
                    }
                    else
                    {
                        // Standard .exe run
                        _desktopManager.RunProcessOnSecureDesktop(exePath, "--secure-mode");
                    }

                    // 3. Switch back after process finishes (RunProcessOnSecureDesktop waits)
                    _desktopManager.SwitchToOriginalDesktop();
                }
                else
                {
                    MessageBox.Show("Failed to create secure desktop.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error establishing secure session: {ex.Message}");
                _desktopManager.SwitchToOriginalDesktop();
            }
            finally
            {
                _desktopManager.Cleanup();
                Shutdown();
            }
        }

        private bool IsRunningAsAdmin()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        private void RestartAsAdmin()
        {
            string exePath = Process.GetCurrentProcess().MainModule?.FileName;
            // Handle dotnet wrapper logic just in case
            if (System.IO.Path.GetFileNameWithoutExtension(exePath).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
            {
                string assemblyLocation = System.Reflection.Assembly.GetEntryAssembly()?.Location;
                if (!string.IsNullOrEmpty(assemblyLocation))
                {
                     exePath = System.IO.Path.ChangeExtension(assemblyLocation, ".exe");
                }
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                UseShellExecute = true,
                WorkingDirectory = Environment.CurrentDirectory,
                FileName = exePath,
                Verb = "runas"
            };

            try
            {
                Process.Start(startInfo);
            }
            catch
            {
                // User cancelled
            }
        }
    }
}
