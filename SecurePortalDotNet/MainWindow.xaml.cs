using System.Windows;
using System.Windows.Interop; // Required for WindowInteropHelper
using Microsoft.Web.WebView2.Wpf; // Required for CoreWebView2CreationProperties
using Microsoft.Web.WebView2.Core; // Required for CoreWebView2Environment
using System.Runtime.InteropServices; // Required for Marshal
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Windows.Controls; // Required for Button, TextBox, PasswordBox
using System.Windows.Media; // Required for VisualTreeHelper

namespace SecurePortalDotNet
{
    public partial class MainWindow : Window
    {
        private IntPtr _hHook = IntPtr.Zero;
        private NativeMethods.LowLevelKeyboardProc _proc;

        public MainWindow()
        {
            InitializeComponent();
            Closing += MainWindow_Closing;
            Loaded += MainWindow_Loaded;

            // Start Clock Logic
            var clockTimer = new System.Windows.Threading.DispatcherTimer();
            clockTimer.Interval = TimeSpan.FromSeconds(1);
            clockTimer.Tick += (s, args) => { 
                txtLocalTime.Text = DateTime.Now.ToString("h:mm tt"); 
                if (txtLocalDate != null) txtLocalDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            };
            clockTimer.Start();
            txtLocalTime.Text = DateTime.Now.ToString("h:mm tt");
            // txtLocalDate might be null initially if InitializeComponent hasn't finished linkage? No, it's after Init.
            // But I'll set it safely in Tick or here.
            try { txtLocalDate.Text = DateTime.Now.ToString("MMMM dd, yyyy"); } catch {}
            
            // Install Keyboard Hook
            _proc = HookCallback;
            using (var curProcess = System.Diagnostics.Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                _hHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _proc,
                    NativeMethods.GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Hide taskbar for kiosk mode
            NativeMethods.ShowWindow(NativeMethods.FindWindow("Shell_TrayWnd", null), NativeMethods.SW_HIDE);
            
            // Ensure window is maximized and topmost
            this.WindowState = WindowState.Maximized;
            this.Topmost = true;

            // Pre-scan Wi-Fi networks in background
            _ = ScanWifiNetworks();
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && (wParam == (IntPtr)NativeMethods.WM_KEYDOWN || wParam == (IntPtr)NativeMethods.WM_SYSKEYDOWN))
            {
                int vkCode = System.Runtime.InteropServices.Marshal.ReadInt32(lParam);

                // Block Windows Keys (L/R)
                if (vkCode == 0x5B || vkCode == 0x5C) return (IntPtr)1;

                // Block Alt+Tab
                if (vkCode == 0x09 && ((System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Alt) == System.Windows.Input.ModifierKeys.Alt)) return (IntPtr)1;

                // Block Ctrl+Esc
                if (vkCode == 0x1B && ((System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) == System.Windows.Input.ModifierKeys.Control)) return (IntPtr)1;
                
                // Block Alt+F4
                if (vkCode == 0x73 && ((System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Alt) == System.Windows.Input.ModifierKeys.Alt)) return (IntPtr)1;
            }
            return NativeMethods.CallNextHookEx(_hHook, nCode, wParam, lParam);
        }

        private System.Windows.Threading.DispatcherTimer? _clipboardTimer;

        private async void StartExam_Click(object sender, RoutedEventArgs e)
        {
            txtStatus.Text = "Initializing Secure Environment...";
            btnStartExam.IsEnabled = false;
            
            try
            {
                // Simple initialization for normal mode
                string exePath = AppDomain.CurrentDomain.BaseDirectory;
                string userDataFolder = System.IO.Path.Combine(exePath, "WebView2Data");
                System.IO.Directory.CreateDirectory(userDataFolder);

                // Initialize WebView2
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await webView.EnsureCoreWebView2Async(env);
                
                // --- ADVANCED SECURITY CONFIGURATION ---
                
                // 1. Disable Browser Features
                webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false; // Disable Right-Click
                webView.CoreWebView2.Settings.AreDevToolsEnabled = false;            // Disable F12 DevTools
                webView.CoreWebView2.Settings.IsStatusBarEnabled = false;            // Hide URL preview on hover
                webView.CoreWebView2.Settings.IsZoomControlEnabled = false;          // Disable Zooming
                webView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = false; // Disable Shortcuts (Ctrl+P, Ctrl+F, etc.)
                webView.CoreWebView2.Settings.IsScriptEnabled = true;                // Scripts required for web apps, but we restrict them below
                webView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = false; // Block alert() popups

                // 2. Block New Windows/Tabs
                webView.CoreWebView2.NewWindowRequested += (s, args) => 
                {
                    args.Handled = true; // Block popups entirely
                    // Optional: You could redirect to current window: args.NewWindow = (CoreWebView2)sender;
                };

                // 3. Inject JavaScript to Block Copy/Paste/Selection/RightClick/Print
                string securityScript = @"
                    document.addEventListener('contextmenu', event => event.preventDefault());
                    document.addEventListener('copy', event => event.preventDefault());
                    document.addEventListener('cut', event => event.preventDefault());
                    document.addEventListener('paste', event => event.preventDefault());
                    document.addEventListener('keydown', event => {
                        // Block Ctrl+C, Ctrl+V, Ctrl+X, Ctrl+P, Ctrl+S, Ctrl+U
                        if (event.ctrlKey && ['c','v','x','p','s','u'].includes(event.key.toLowerCase())) {
                            event.preventDefault();
                        }
                        // Block F12, F5, F11
                        if (['F12','F5','F11'].includes(event.key)) {
                            event.preventDefault();
                        }
                    });
                    // Disable text selection (optional, might be annoying for coding exams)
                    // document.onselectstart = function() { return false; }; 
                    
                    // Watermark (Optional security feature)
                    var wm = document.createElement('div');
                    wm.style.cssText = 'position:fixed;top:10px;right:10px;opacity:0.3;pointer-events:none;z-index:9999;color:red;font-weight:bold;';
                    wm.innerText = 'SECURE EXAM MODE - MONITORED';
                    document.body.appendChild(wm);
                ";
                await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(securityScript);

                // 4. Clear Clipboard Periodically
                _clipboardTimer = new System.Windows.Threading.DispatcherTimer();
                _clipboardTimer.Interval = TimeSpan.FromMilliseconds(500); // Check every 0.5 seconds
                _clipboardTimer.Tick += (s, args) => 
                {
                    try { Clipboard.Clear(); } catch {} // clearing clipboard
                };
                _clipboardTimer.Start();

                // 5. Anti-Cheat: Process Monitor
                var blacklistTimer = new System.Windows.Threading.DispatcherTimer();
                blacklistTimer.Interval = TimeSpan.FromSeconds(2);
                blacklistTimer.Tick += async (s, args) => 
                {
                    await Task.Run(() => 
                    {
                        string[] blacklistedApps = new[] 
                        { 
                            "SnippingTool", "Notepad", "Calculator", "TeamViewer", "AnyDesk", 
                            "Discord", "Skype", "Slack", "Zoom", "Telegram", "WhatsApp", 
                            "Obs64", "XSplit", "GameBar", "QuickAssist", "PowerToys"
                        };

                        foreach (var processName in blacklistedApps)
                        {
                            foreach (var process in System.Diagnostics.Process.GetProcessesByName(processName))
                            {
                                try 
                                { 
                                    process.Kill(); 
                                    Dispatcher.Invoke(() => 
                                    {
                                        txtStatus.Text = $"Security Alert: {processName} blocked.";
                                        txtStatus.Foreground = System.Windows.Media.Brushes.OrangeRed;
                                    });
                                } 
                                catch {}
                            }
                        }
                    });
                };
                blacklistTimer.Start();

                // 5. Monitor Focus Loss (Anti-Alt-Tab Check)
                this.Deactivated += (s, args) => 
                {
                    // If user manages to alt-tab out, bring back immediately (aggressive)
                    this.Topmost = true;
                    this.Activate();
                    this.Focus();
                };

                // Update URL bar when navigation happens
                webView.CoreWebView2.NavigationCompleted += (s, args) =>
                {
                    txtUrl.Text = webView.Source?.ToString() ?? "";
                    btnBack.IsEnabled = webView.CanGoBack;
                    btnForward.IsEnabled = webView.CanGoForward;
                };
                
                // Navigate to initial URL
                webView.Source = new Uri(txtUrl.Text);

                // Hide start panel
                txtStatus.Text = "Exam Mode Active. Good Luck!";
                await Task.Delay(1000); // Show success message briefly
                startPanel.Visibility = Visibility.Collapsed;
                
                // 6. Enforce Always On Top (Aggressive)
                var topmostTimer = new System.Windows.Threading.DispatcherTimer();
                topmostTimer.Interval = TimeSpan.FromMilliseconds(500);
                topmostTimer.Tick += (s, args) => 
                {
                    this.Topmost = true;
                    this.Activate();
                    this.Focus();
                    
                    try {
                        var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                        NativeMethods.SetWindowPos(handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, 
                            NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_SHOWWINDOW);
                    } catch {}
                };
                topmostTimer.Start();
            }
            catch (Exception ex)
            {
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                txtStatus.Text = $"Error: {ex.Message}";
                btnStartExam.IsEnabled = true;
                
                MessageBox.Show($"Failed to initialize browser.\n\nError: {ex.Message}\nHResult: 0x{ex.HResult:X}");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (webView.CoreWebView2 != null && webView.CanGoBack)
                webView.GoBack();
        }

        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (webView.CoreWebView2 != null && webView.CanGoForward)
                webView.GoForward();
        }

        private void BtnReload_Click(object sender, RoutedEventArgs e)
        {
            if (webView.CoreWebView2 != null)
                webView.Reload();
        }

        private void BtnGo_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUrl();
        }

        private void TxtUrl_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                NavigateToUrl();
            }
        }

        private void NavigateToUrl()
        {
            if (webView.CoreWebView2 == null) return;
            
            string url = txtUrl.Text.Trim();
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "https://" + url;
            
            try
            {
                webView.Source = new Uri(url);
            }
            catch
            {
                txtUrl.Text = webView.Source?.ToString() ?? "";
            }
        }

        private string GetCurrentDesktopName()
        {
            try
            {
                IntPtr hDesktop = NativeMethods.GetThreadDesktop(NativeMethods.GetCurrentThreadId());
                int lengthNeeded = 0;
                NativeMethods.GetUserObjectInformation(hDesktop, NativeMethods.UOI_NAME, IntPtr.Zero, 0, out lengthNeeded);
                
                if (lengthNeeded > 0)
                {
                    IntPtr ptr = Marshal.AllocHGlobal(lengthNeeded);
                    NativeMethods.GetUserObjectInformation(hDesktop, NativeMethods.UOI_NAME, ptr, lengthNeeded, out lengthNeeded);
                    string name = Marshal.PtrToStringUni(ptr) ?? "Null";
                    Marshal.FreeHGlobal(ptr);
                    return name;
                }
            }
            catch {}
            return "ErrorRetrieving";
        }

        private void MainWindow_SourceInitialized(object? sender, EventArgs e)
        {
            // Logic moved to StartExam_Click
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_hHook != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hHook);
                _hHook = IntPtr.Zero;
            }
        }

        // --- Menu Logic ---
        
        private async void BtnMenu_Click(object sender, RoutedEventArgs e)
        {
            if (menuPopup.Visibility == Visibility.Visible)
            {
                ClosePopup(menuPopup);
            }
            else
            {
                await ShowPopup(menuPopup);
            }
        }

        private void MenuPopup_Close_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
             ClosePopup(menuPopup);
        }

        private async Task ShowPopup(UIElement popup)
        {
            // Capture Screenshot
            if (webView.Visibility == Visibility.Visible && webView.CoreWebView2 != null)
            {
                try
                {
                    using (var ms = new System.IO.MemoryStream())
                    {
                        await webView.CoreWebView2.CapturePreviewAsync(Microsoft.Web.WebView2.Core.CoreWebView2CapturePreviewImageFormat.Png, ms);
                        var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                        bitmap.BeginInit();
                        bitmap.StreamSource = ms;
                        bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        imgCapture.Source = bitmap;
                        imgCapture.Visibility = Visibility.Visible;
                    }
                }
                catch { }
            }
            
            webView.Visibility = Visibility.Hidden;
            popup.Visibility = Visibility.Visible;
        }

        private void ClosePopup(UIElement popup)
        {
            popup.Visibility = Visibility.Collapsed;
            
            // formatting
            if (menuPopup.Visibility != Visibility.Visible && wifiPopup.Visibility != Visibility.Visible)
            {
                webView.Visibility = Visibility.Visible;
                imgCapture.Visibility = Visibility.Hidden;
                imgCapture.Source = null; // clear memory
            }
        }

        // --- Wi-Fi Manager Logic ---

        public class WifiNetwork
        {
            public string Ssid { get; set; } = "";
            public string SignalStrength { get; set; } = "";
            public string Bssid { get; set; } = "";
            public Visibility IsSecure { get; set; } = Visibility.Visible;
            public bool IsKnown { get; set; } = false;
            public string Authentication { get; set; } = ""; // WPA2-Personal, Open, etc.
            public string Encryption { get; set; } = "";     // AES, TKIP, None
            public bool IsConnected { get; set; } = false;
            public string SignalIcon { get; set; } = "\xE871"; // Default 1 bar
        }

        private string GetConnectedSsid()
        {
            try
            {
                var process = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = "wlan show interfaces",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        StandardOutputEncoding = System.Text.Encoding.UTF8
                    }
                };
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                foreach (var line in output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("SSID") && trimmed.Contains(":"))
                    {
                        return trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                    }
                }
            }
            catch {}
            return "";
        }

        private HashSet<string> _knownNetworks = new HashSet<string>();

        private async void BtnWifi_Click(object sender, RoutedEventArgs e)
        {
            menuPopup.Visibility = Visibility.Collapsed; // Close menu if open
            await ShowPopup(wifiPopup);
            await ScanWifiNetworks(); // Await the scan
        }

        private void WifiPopup_Close_Click(object sender, RoutedEventArgs e)
        {
            ClosePopup(wifiPopup);
        }

        private async void BtnScanWifi_Click(object sender, RoutedEventArgs e)
        {
            await ScanWifiNetworks();
        }

        private async void BtnInlineAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is WifiNetwork network)
            {
                if (network.IsConnected)
                {
                    // Disconnect
                    await Task.Run(() => RunNetshCommand("wlan disconnect interface=\"Wi-Fi\""));
                    await ScanWifiNetworks(); // Refresh to show changes
                }
                else
                {
                    // Connect
                    string password = "";
                    if (network.IsSecure == Visibility.Visible)
                    {
                        // Find inline password box
                        var parent = FindParent<StackPanel>(btn); 
                        // The button is inside a StackPanel "ExpandedSection". The password pnl is a sibling in that stackpanel.
                        // Actually, my XAML has Btn inside ExpandedSection stackpanel. Password is sibling "pnlInlinePassword".
                        // Wait, FindParent finds visual parent.
                        // Let's find the PasswordBox "txtInlinePassword" by name inside the container.
                        
                        var passwordBox = FindChild<PasswordBox>(parent, "txtInlinePassword");
                        if (passwordBox != null) password = passwordBox.Password;
                    }

                    btn.IsEnabled = false;
                    btn.Content = "Connecting...";

                    bool success = await Task.Run(() => ConnectToWifi(network, password));

                    if (success)
                    {
                        await ScanWifiNetworks(); // Refresh list to update status
                        // wifiPopup.Visibility = Visibility.Collapsed; // Creating Windows-like feel: don't close immediately?
                        // Actually Windows closes it if successful? Or updates status.
                        // Let's close it for success to let user back to browser.
                         ClosePopup(wifiPopup);
                    }
                    else
                    {
                        MessageBox.Show($"Failed to connect to {network.Ssid}.", "Connection Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                        btn.IsEnabled = true;
                        btn.Content = "Connect";
                    }
                }
            }
        }

        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (true)
            {
                DependencyObject parentObject = VisualTreeHelper.GetParent(child);
                if (parentObject == null) return null;
                if (parentObject is T parent) return parent;
                child = parentObject;
            }
        }

        public static T FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild && (child as FrameworkElement)?.Name == childName)
                    return typedChild;

                var result = FindChild<T>(child, childName);
                if (result != null) return result;
            }
            return null;
        }

        private bool ConnectToWifi(WifiNetwork network, string password)
        {
            try
            {
                // 1. If Known, just connect
                if (network.IsKnown)
                {
                    return RunNetshCommand($"wlan connect name=\"{network.Ssid}\"");
                }

                // 2. If New, create profile first
                string profileXml = GenerateProfileXml(network, password);
                string fileName = System.IO.Path.GetTempPath() + "wifi_profile.xml";
                System.IO.File.WriteAllText(fileName, profileXml);

                // Add Profile
                bool added = RunNetshCommand($"wlan add profile filename=\"{fileName}\"");
                System.IO.File.Delete(fileName); // Cleanup

                if (!added) return false;

                // 3. Connect
                // Give it a moment to register the profile
                System.Threading.Thread.Sleep(500);
                return RunNetshCommand($"wlan connect name=\"{network.Ssid}\"");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return false;
            }
        }

        private string GenerateProfileXml(WifiNetwork network, string password)
        {
            string hexSsid = BitConverter.ToString(System.Text.Encoding.Default.GetBytes(network.Ssid)).Replace("-", "");
            
            // Map auth/cipher to XML values
            string auth = "WPA2PSK";
            string encryption = "AES";
            string keyMaterial = "";

            if (network.Authentication.Contains("Open"))
            {
                auth = "open";
                encryption = "none";
            }
            else if (network.Authentication.Contains("WPA2"))
            {
                auth = "WPA2PSK";
                encryption = "AES"; // Default for WPA2
                keyMaterial = $"<sharedKey><keyType>passPhrase</keyType><protected>false</protected><keyMaterial>{password}</keyMaterial></sharedKey>";
            }
            // Basic fallback for WPA
            else if (network.Authentication.Contains("WPA"))
            {
                auth = "WPAPSK";
                encryption = "TKIP";
                 keyMaterial = $"<sharedKey><keyType>passPhrase</keyType><protected>false</protected><keyMaterial>{password}</keyMaterial></sharedKey>";
            }

            return $@"<?xml version=""1.0""?>
<WLANProfile xmlns=""http://www.microsoft.com/networking/WLAN/profile/v1"">
	<name>{network.Ssid}</name>
	<SSIDConfig>
		<SSID>
			<hex>{hexSsid}</hex>
			<name>{network.Ssid}</name>
		</SSID>
	</SSIDConfig>
	<connectionType>ESS</connectionType>
	<connectionMode>auto</connectionMode>
	<MSM>
		<security>
			<authEncryption>
				<authentication>{auth}</authentication>
				<encryption>{encryption}</encryption>
				<useOneX>false</useOneX>
			</authEncryption>
            {keyMaterial}
		</security>
	</MSM>
</WLANProfile>";
        }

        private bool RunNetshCommand(string arguments)
        {
            try
            {
                var process = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = arguments,
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch { return false; }
        }

        private async Task ScanWifiNetworks()
        {
            // lstWifiNetworks.ItemsSource = null;
            // btnConnectWifi.IsEnabled = false; // Removed
            // pnlPassword.Visibility = Visibility.Collapsed; // Removed
            
            var networks = await Task.Run(async () =>
            {
                // 0. Trigger Native Scan
                NativeWifi.Scan();
                await Task.Delay(4000); // Give Windows time to scan (standard 4s wait)

                // 1. Get Current Connection
                string currentSsid = GetConnectedSsid();

                // 2. Get Known Profiles
                var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                try {
                    // ... (existing profile fetching code is okay) ...
                    var pProcess = new System.Diagnostics.Process {
                        StartInfo = new System.Diagnostics.ProcessStartInfo {
                            FileName = "netsh", Arguments = "wlan show profiles",
                            RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true,
                            StandardOutputEncoding = System.Text.Encoding.UTF8
                        }
                    };
                    pProcess.Start();
                    string pOutput = pProcess.StandardOutput.ReadToEnd();
                    pProcess.WaitForExit();
                    
                    foreach (var line in pOutput.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
                        if (line.Contains("Profile") && line.Contains(":")) {
                            known.Add(line.Substring(line.IndexOf(':') + 1).Trim());
                        }
                    }
                } catch {}
                _knownNetworks = known;

                // 3. Scan Available Networks
                var uniqueNetworks = new Dictionary<string, WifiNetwork>(StringComparer.OrdinalIgnoreCase);
                
                // Always ensure the connected network is in the list first
                if (!string.IsNullOrEmpty(currentSsid))
                {
                    uniqueNetworks[currentSsid] = new WifiNetwork 
                    { 
                        Ssid = currentSsid, 
                        IsKnown = true, 
                        IsConnected = true,
                        SignalStrength = "Signal: 100% (Connected)",
                        SignalIcon = "\xE874" // Full bars
                    };
                }
                
                try
                {
                    var process = new System.Diagnostics.Process
                    {
                        StartInfo = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = "netsh",
                            Arguments = "wlan show networks mode=bssid",
                            RedirectStandardOutput = true,
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            StandardOutputEncoding = System.Text.Encoding.UTF8 // Ensure encoding
                        }
                    };
                    process.Start();
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    WifiNetwork? current = null;

                    foreach (var line in lines)
                    {
                        string trimmed = line.Trim();

                        if (trimmed.StartsWith("SSID") && trimmed.Contains(":"))
                        {
                            string ssid = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                            
                            // Check Valid SSID
                            if (!string.IsNullOrEmpty(ssid))
                            {
                                if (uniqueNetworks.ContainsKey(ssid)) 
                                {
                                    current = uniqueNetworks[ssid];
                                    if (current.IsConnected) current.IsKnown = known.Contains(ssid); 
                                }
                                else
                                {
                                    current = new WifiNetwork 
                                    { 
                                        Ssid = ssid, 
                                        IsKnown = known.Contains(ssid),
                                        IsConnected = ssid.Equals(currentSsid, StringComparison.OrdinalIgnoreCase)
                                    };
                                    uniqueNetworks[ssid] = current;
                                }
                            }
                            else 
                            { 
                                current = null; // Ignore header or empty SSID
                            }
                        }
                        else if (current != null)
                        {
                            if (trimmed.StartsWith("Signal") && trimmed.Contains(":"))
                            {
                                string signalPart = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim().Replace("%", "");
                                if (int.TryParse(signalPart, out int signal))
                                {
                                    // Keep existing logic: prevent overwriting connected signal with weaker BSSID signal
                                    int currentSignal = 0;
                                    int.TryParse(current.SignalStrength.Replace("Signal: ", "").Replace("%", "").Replace(" (Connected)", ""), out currentSignal);
                                    
                                    if (signal > currentSignal && !current.SignalStrength.Contains("(Connected)")) 
                                    {
                                        current.SignalStrength = $"Signal: {signal}%";
                                        
                                        // Assign Icon
                                        if (signal >= 80) current.SignalIcon = "\xE874";      // Full
                                        else if (signal >= 60) current.SignalIcon = "\xE873"; // 3 bars
                                        else if (signal >= 40) current.SignalIcon = "\xE872"; // 2 bars
                                        else current.SignalIcon = "\xE871";                   // 1 bar
                                    }
                                }
                            }
                            else if (trimmed.StartsWith("Authentication") && trimmed.Contains(":"))
                            {
                                string auth = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                                // Only update if not already set or prioritize Open/WPA2
                                if (string.IsNullOrEmpty(current.Authentication) || current.Authentication == "Open")
                                     current.Authentication = auth;
                                
                                if (auth.Contains("Open")) current.IsSecure = Visibility.Collapsed;
                                else current.IsSecure = Visibility.Visible;
                            }
                            else if (trimmed.StartsWith("Encryption") && trimmed.Contains(":"))
                            {
                                current.Encryption = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                            }
                        }
                    }
                }
                catch { }

                // Sort: Connected -> Known -> Signal
                return uniqueNetworks.Values
                    .OrderByDescending(n => n.IsConnected)
                    .ThenByDescending(n => n.IsKnown)
                    .ThenByDescending(n => 
                    {
                        int.TryParse(n.SignalStrength.Replace("Signal: ", "").Replace("%", "").Replace(" (Connected)", ""), out int s);
                        return s;
                    })
                    .ToList();
            });

            lstWifiNetworks.ItemsSource = networks;
        }

        private void LstWifiNetworks_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Logic handled by inline buttons now
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            // Restore taskbar before exiting
            NativeMethods.ShowWindow(NativeMethods.FindWindow("Shell_TrayWnd", null), NativeMethods.SW_SHOW);
            Application.Current.Shutdown();
        }
    }
}