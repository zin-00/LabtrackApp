using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Helper;
using WinFormsApp1.Model;
using WinFormsApp1.Service;
using WinFormsApp1.Config;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private WebSocketService _webSocketService;
        private HttpService _httpService;
        private BrowserMonitorService _browserMonitorService;
        private System.Timers.Timer _heartbeatTimer;
        private DateTime _lastHeartbeatTime = DateTime.MinValue;

        // Load from config file instead of hardcoded values
        private AppSettings _appSettings;
        private string _currentIp;
        private string _currentMac; // Store MAC address for event matching
        private bool isUnlocked = false;
        private bool _offlineStatusSent = false; // Track if we already sent offline

        // Constants for Windows messages
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_KEYDOWN = 0x0100;

        // Debug message queue
        private List<string> debugMessages = new List<string>();
        private const int MAX_DEBUG_MESSAGES = 15;

        // Safe exit key combination tracking (Z + I + N)
        private bool _zKeyPressed = false;
        private bool _iKeyPressed = false;
        private bool _nKeyPressed = false;

        

        public Form1()
        {
            InitializeComponent();

            // CRITICAL: Set form properties for proper key capture
            this.KeyPreview = true;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true; // Always on top when locked
            this.Shown += Form1_Shown; // Ensure window shows properly on startup

            this.FormClosing += Form1_FormClosing;
            AppDomain.CurrentDomain.ProcessExit += new EventHandler(OnProcessExit);

            // Handle system shutdown/logoff
            SystemEvents.SessionEnding += SystemEvents_SessionEnding;

            //this.BackColor = System.Drawing.ColorTranslator.FromHtml("#043915");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // Ensure window is visible and focused when first shown
            this.Activate();
            this.BringToFront();
            this.Focus();
            AddDebugMessage("Application window activated and brought to front", "UI");
        }

        private void SystemEvents_SessionEnding(object sender, SessionEndingEventArgs e)
        {
            AddDebugMessage($"System session ending: {e.Reason}", "System");

            // Prevent cancellation - let Windows shutdown proceed
            // e.Cancel = false; (default)

            // Try to send offline status before system shuts down
            TrySendOfflineStatus(timeout: 2000).Wait(TimeSpan.FromSeconds(3));
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Initialize debug label
            debug_lbl.Text = "Initializing application...";

            // Load configuration
            _appSettings = AppSettings.LoadOrCreate();
            AddDebugMessage($"Config loaded from: {AppSettings.GetConfigPath()}", "Config");

            // Subscribe to startup helper debug messages
            StartupHelper.OnDebugMessage += (message) =>
            {
                AddDebugMessage(message, "Startup");
            };

            // Register for startup on boot
            bool startupRegistered = StartupHelper.RegisterStartupWithTaskScheduler();
            if (startupRegistered)
            {
                AddDebugMessage("Application successfully registered for startup", "Registration");
            }
            else
            {
                AddDebugMessage("Failed to register application for startup", "Registration");
            }

            _currentIp = NetworkHelper.GetIpAddress();
            AddDebugMessage($"IP Address: {_currentIp}", "Network");

            bool reverbConnected = await TestReverbConnection();
            if (!reverbConnected)
            {
                AddDebugMessage("Reverb server not accessible. Events disabled.", "Warning");

                // Ask user if they want to change settings
                if (DialogResult.Yes == MessageBox.Show(
                    "Cannot connect to Reverb server. Would you like to change the server settings?",
                    "Connection Error",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question))
                {
                    ShowSettingsDialog();
                    reverbConnected = await TestReverbConnection();
                }
            }

            InitializeServices();

            await InitializeWebSocket();
            StartHeartBeat();

            await SetOnlineStatus(true);

            string mac = NetworkHelper.GetMacAddress();
            _currentMac = mac; // Store for event matching
            AddDebugMessage($"MAC Address: {mac}", "Network");

            timer_lbl.Text = "00:00:00";
            timer2.Interval = 1000;
            timer2.Tick += timer2_Tick;
            timer2.Start();

            data_lbl.Text = DateTime.Now.ToString("ddd, dd MMM yyyy");

            Ip_lbl.Text = _currentIp;
            mc_lbl.Text = mac;

            // Check if computer is already registered
            var status = await _httpService.GetComputerStatus(_currentIp);

            if (status == null)
            {
                // Computer not registered, register it now
                AddDebugMessage("Computer not registered, attempting registration", "Registration");
                bool result = await RegisterComputer(_currentIp, mac);

                if (!result)
                {
                    con_lbl.Text = "Connection Failed";
                    state_lbl.Text = "Unknown";
                    AddDebugMessage("Failed to register computer. Check connection.", "Registration Error");
                }
                else
                {
                    // Get the status after successful registration
                    status = await _httpService.GetComputerStatus(_currentIp);
                    if (status != null)
                    {
                        UpdateStatusUI(status);
                    }
                }
            }
            else
            {
                // Computer already registered, just update UI
                AddDebugMessage("Computer already registered", "Registration");
                UpdateStatusUI(status);
            }

            // Disable Task Manager initially
            RegistryHelper.SetTaskManager(false);

            // Disable keyboard and mouse initially (app starts in locked state)
            KeyboardHelper.DisableInput();
            AddDebugMessage("Keyboard disabled - application started in locked state", "Security");

            AddDebugMessage("Application initialized successfully", "System");

            bool endpointExists = await _httpService.CheckBrowserActivityEndpoint();
            if (!endpointExists)
            {
                AddDebugMessage("Browser activity endpoint not found. Monitoring disabled.", "Warning");
            }
            else
            {
                AddDebugMessage("Browser activity endpoint available", "API Check");
            }

            AddDebugMessage("Application initialized successfully", "System");
        }

        /// <summary>
        /// Show settings dialog to change server URLs
        /// </summary>
        private void ShowSettingsDialog()
        {
            // Temporarily disable TopMost to allow settings dialog to show
            bool wasTopMost = this.TopMost;
            this.TopMost = false;

            // Enable keyboard for settings input
            KeyboardHelper.EnableInput();
            AddDebugMessage("Keyboard enabled for settings", "Security");

            using (var settingsForm = new SettingsForm(_appSettings))
            {
                settingsForm.TopMost = true; // Make settings dialog TopMost instead
                if (settingsForm.ShowDialog() == DialogResult.OK)
                {
                    AddDebugMessage("Settings changed, please restart the application", "Settings");
                    MessageBox.Show("Settings saved. Please restart the application for changes to take effect.", "Settings Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Disable keyboard again if still locked
            if (!isUnlocked)
            {
                KeyboardHelper.DisableInput();
                AddDebugMessage("Keyboard disabled - computer locked", "Security");
            }

            // Restore TopMost state
            this.TopMost = wasTopMost;
        }

        private void InitializeServices()
        {
            _httpService = new HttpService(_appSettings.ServerUrl);

            // Subscribe to HTTP service debug messages to see what's being sent
            _httpService.DebugMessage += (sender, message) =>
            {
                AddDebugMessage(message, "HTTP");
            };

            _webSocketService = new WebSocketService(_appSettings.ReverbUrl, _appSettings.ReverbKey);
            _webSocketService.MessageReceived += WebSocketService_MessageReceived;
            _webSocketService.ConnectionStatusChanged += WebSocketService_ConnectionStatusChanged;

            _browserMonitorService = new BrowserMonitorService(_httpService, _currentIp);
        }

        private void StartBrowserMonitoring()
        {
            _browserMonitorService.StartMonitoring();
            AddDebugMessage("Browser monitoring started", "Monitoring");
        }

        private async Task<bool> TestReverbConnection()
        {
            try
            {
                using (var testSocket = new ClientWebSocket())
                {
                    var uri = new Uri($"{_appSettings.ReverbUrl}/app/{_appSettings.ReverbKey}?protocol=7&client=test");
                    var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

                    AddDebugMessage("Testing Reverb connection", "Connection Test");
                    await testSocket.ConnectAsync(uri, timeout.Token);

                    if (testSocket.State == WebSocketState.Open)
                    {
                        AddDebugMessage("Reverb connection test: SUCCESS", "Connection Test");
                        await testSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Test complete", CancellationToken.None);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Reverb connection test FAILED: {ex.Message}", "Connection Test");
            }

            return false;
        }

        private async Task InitializeWebSocket()
        {
            AddDebugMessage("Connecting to WebSocket", "WebSocket");
            await _webSocketService.ConnectAsync(_currentIp);
        }

        private void StartHeartBeat()
        {
            _heartbeatTimer = new System.Timers.Timer(30000); // 30 seconds
            _heartbeatTimer.Elapsed += async (sender, e) => await SendHeartbeat();
            _heartbeatTimer.AutoReset = true;
            _heartbeatTimer.Start();

            // Initialize last heartbeat time
            _lastHeartbeatTime = DateTime.UtcNow;
            AddDebugMessage("Heartbeat timer started", "Heartbeat");
        }

        private async Task SendHeartbeat()
        {
            bool success = await _httpService.SendHeartbeat(_currentIp);
            if (success)
            {
                _lastHeartbeatTime = DateTime.UtcNow;
                AddDebugMessage("Heartbeat sent successfully", "Heartbeat");
            }
            else
            {
                AddDebugMessage("Heartbeat failed", "Heartbeat Error");
            }
        }

        private async Task<bool> GetOrRegisterComputerStatus(string ip, string mac)
        {
            var status = await _httpService.GetComputerStatus(ip);

            if (status == null)
            {
                AddDebugMessage("Computer not registered, attempting registration", "Registration");
                return await RegisterComputer(ip, mac);
            }

            UpdateStatusUI(status);
            return true;
        }

        private async Task<bool> RegisterComputer(string ip, string mac)
        {
            var computer = new ComputerStatus
            {
                IpAddress = ip,
                MacAddress = mac,
                ComputerNumber = Environment.MachineName,
                Status = "active",
                IsOnline = true,
                IsLocked = true
            };

            bool success = await _httpService.RegisterComputer(computer);
            if (success)
            {
                AddDebugMessage("Computer registered successfully!", "Registration Success");
                return true;
            }

            AddDebugMessage("Registration failed", "Registration Error");
            return false;
        }

        private void UpdateStatusUI(ComputerStatus status)
        {
            this.Invoke((MethodInvoker)delegate
            {
                Pc_lbl.Text = status.PcNumber ?? "N/A";
                con_lbl.Text = status.IsOnline ? "Online" : "Offline";
                state_lbl.Text = status.IsLocked ? "Locked" : "Unlocked";
                lab_lbl.Text = status.LabName ?? "N/A";
            });
        }

        private async Task SetOnlineStatus(bool isOnline)
        {
            bool success = await _httpService.SetOnlineStatus(_currentIp, isOnline);
            if (success)
            {
                AddDebugMessage($"Online status set to: {isOnline}", "Server");
            }
            else
            {
                AddDebugMessage("Failed to set online status", "Server Error");
            }
        }

        // WebSocket event handlers
        private void WebSocketService_MessageReceived(object sender, WebSocketMessage e)
        {
            ProcessWebSocketMessage(e);
        }

        private void WebSocketService_ConnectionStatusChanged(object sender, string status)
        {
            AddDebugMessage($"WebSocket: {status}", "WebSocket");
        }

        private void ProcessWebSocketMessage(WebSocketMessage message)
        {
            try
            {
                var eventName = message.Event;
                var data = message.Data;

                // Log all events for debugging
                AddDebugMessage($"Event: {eventName}", "WebSocket");

                // Handle MainEvent format from Laravel (type, action, data)
                if (eventName == "MainEvent")
                {
                    HandleMainEvent(data);
                    return;
                }

                if (eventName == "ComputerUnlockRequested")
                {
                    string ip = data?["ip_address"]?.ToString() ?? "Unknown";
                    string rfidUid = data?["rfid_uid"]?.ToString();

                    // Only unlock if this event is for THIS computer
                    if (ip != _currentIp)
                    {
                        return;
                    }

                    this.Invoke((MethodInvoker)delegate
                    {
                        state_lbl.Text = "Unlocked";
                        UnlockComputer(rfidUid);
                    });
                }
                else if (eventName == "SetOnlineEvent")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        con_lbl.Text = "Online";
                    });
                }
                else if (eventName == "HeartbeatAck")
                {
                    _lastHeartbeatTime = DateTime.UtcNow;

                    this.Invoke((MethodInvoker)delegate
                    {
                        con_lbl.Text = "Online";
                        con_lbl.ForeColor = Color.Green;
                    });
                }
                else if (eventName == "ComputerWentOffline")
                {
                    string ip = data?["ip_address"]?.ToString() ?? "Unknown";

                    this.Invoke((MethodInvoker)delegate
                    {
                        if (ip == _currentIp)
                        {
                            // Only update connection status, NOT lock state
                            con_lbl.Text = "Offline";
                            con_lbl.ForeColor = Color.Red;
                            // state_lbl should remain "Locked" or "Unlocked" - don't change it here
                        }
                    });
                }
                else if (eventName == "ComputerLockRequested")
                {
                    string ip = data?["ip_address"]?.ToString() ?? "Unknown";

                    // Only lock if this event is for THIS computer
                    if (ip != _currentIp)
                    {
                        return;
                    }

                    this.Invoke((MethodInvoker)delegate
                    {
                        state_lbl.Text = "Locked";
                        LockComputer();
                    });
                }
                else
                {
                    AddDebugMessage($"Unhandled Event: {eventName}", "WebSocket Event");
                }
            }
            catch (Exception ex)
            {
                AddDebugMessage($"WebSocket parse error: {ex.Message}", "WebSocket Error");
            }
        }

        /// <summary>
        /// Handle MainEvent format from Laravel: { type: "computer", action: "lock/unlock", data: {...} }
        /// </summary>
        private void HandleMainEvent(JToken eventData)
        {
            try
            {
                string type = eventData?["type"]?.ToString();
                string action = eventData?["action"]?.ToString();
                var data = eventData?["data"];

                AddDebugMessage($"MainEvent: type={type}, action={action}", "WebSocket");

                if (type != "computer")
                {
                    AddDebugMessage($"Ignoring MainEvent with type: {type}", "WebSocket");
                    return;
                }

                // Get computer data - can be nested or direct
                string macAddress = data?["mac_address"]?.ToString();
                string ipAddress = data?["ip_address"]?.ToString();

                // Check if this event is for THIS computer (match by MAC or IP)
                bool isForThisComputer = false;
                
                if (!string.IsNullOrEmpty(macAddress) && macAddress.Equals(_currentMac, StringComparison.OrdinalIgnoreCase))
                {
                    isForThisComputer = true;
                }
                else if (!string.IsNullOrEmpty(ipAddress) && ipAddress == _currentIp)
                {
                    isForThisComputer = true;
                }

                if (!isForThisComputer)
                {
                    AddDebugMessage($"Ignoring MainEvent for different computer (MAC: {macAddress}, IP: {ipAddress})", "WebSocket");
                    return;
                }

                AddDebugMessage($"MainEvent is for THIS computer. Action: {action}", "WebSocket");

                // Handle lock/unlock actions
                if (action == "lock")
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        state_lbl.Text = "Locked";
                        LockComputer();
                    });
                }
                else if (action == "unlock")
                {
                    string rfidUid = data?["rfid_uid"]?.ToString();
                    
                    this.Invoke((MethodInvoker)delegate
                    {
                        state_lbl.Text = "Unlocked";
                        UnlockComputer(rfidUid);
                    });
                }
                else
                {
                    AddDebugMessage($"Unknown MainEvent action: {action}", "WebSocket");
                }
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Error handling MainEvent: {ex.Message}", "WebSocket Error");
            }
        }

        /// <summary>
        /// Try to send offline status with timeout protection
        /// </summary>
        private async Task TrySendOfflineStatus(int timeout = 3000)
        {
            // Prevent duplicate offline sends
            if (_offlineStatusSent)
            {
                AddDebugMessage("Offline status already sent, skipping", "Shutdown");
                return;
            }

            _offlineStatusSent = true;

            try
            {
                AddDebugMessage("Attempting to send offline status...", "Shutdown");

                // Create timeout for the entire operation
                using (var cts = new CancellationTokenSource(timeout))
                {
                    await SetOnlineStatus(false);
                    AddDebugMessage("✅ Offline status sent successfully", "Shutdown");
                }
            }
            catch (OperationCanceledException)
            {
                AddDebugMessage("⚠️ Offline status request timed out", "Shutdown");
            }
            catch (Exception ex)
            {
                AddDebugMessage($"⚠️ Error sending offline status: {ex.Message}", "Shutdown");
            }
        }

        // Improved Task Manager control method
        public void SetTaskManager(bool enable)
        {
            try
            {
                RegistryKey objRegistryKey = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Policies\System");

                if (enable)
                {
                    if (objRegistryKey.GetValue("DisableTaskMgr") != null)
                    {
                        objRegistryKey.DeleteValue("DisableTaskMgr");
                        AddDebugMessage("Task Manager enabled", "Security");
                    }
                    else
                    {
                        AddDebugMessage("Task Manager already enabled", "Security");
                    }
                }
                else
                {
                    objRegistryKey.SetValue("DisableTaskMgr", "1", RegistryValueKind.DWord);
                    AddDebugMessage("Task Manager disabled", "Security");
                }

                objRegistryKey.Close();
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Failed to set Task Manager state: {ex.Message}", "Security Error");
            }
        }

        // Method to add debug messages to the label
        private void AddDebugMessage(string message, string title = "Debug")
        {
            string formattedMessage = $"[{DateTime.Now:HH:mm:ss}] {title}: {message}";

            // Add to the beginning of the list (newest first)
            debugMessages.Insert(0, formattedMessage);

            // Limit the number of messages
            if (debugMessages.Count > MAX_DEBUG_MESSAGES)
            {
                debugMessages = debugMessages.Take(MAX_DEBUG_MESSAGES).ToList();
            }

            // Update debug label on UI thread
            if (debug_lbl.InvokeRequired)
            {
                debug_lbl.Invoke(new System.Action(() =>
                {
                    debug_lbl.Text = string.Join(Environment.NewLine, debugMessages);
                }));
            }
            else
            {
                debug_lbl.Text = string.Join(Environment.NewLine, debugMessages);
            }

            Console.WriteLine(formattedMessage);
        }

        private void EnableTaskManager()
        {
            SetTaskManager(true);
        }

        private void disableTaskManager()
        {
            SetTaskManager(false);
        }

        private async void UnlockComputer(string rfidUid)
        {
            // Prevent duplicate unlock calls
            if (isUnlocked)
            {
                AddDebugMessage("Computer already unlocked, ignoring unlock request", "Security");
                return;
            }

            isUnlocked = true;
            EnableTaskManager();

            // Enable keyboard when unlocked
            KeyboardHelper.EnableInput();
            AddDebugMessage($"Keyboard enabled - computer unlocked by RFID: {rfidUid}", "Security");

            // Set the RFID UID in the browser monitor
            _browserMonitorService.SetRfidUid(rfidUid);

            // Start browser monitoring
            StartBrowserMonitoring();

            // Notify server that computer is now unlocked
            try
            {
                bool success = await _httpService.SetLockStatus(_currentIp, false);
                if (success)
                {
                    AddDebugMessage("Server notified: Computer unlocked", "Server");
                }
                else
                {
                    AddDebugMessage("Failed to notify server of unlock status", "Server Error");
                }
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Error notifying server: {ex.Message}", "Server Error");
            }

            AddDebugMessage($"Computer unlocked by RFID: {rfidUid}", "Security");
            this.TopMost = false;
            this.Hide();
        }

        private async void LockComputer()
        {
            // Always ensure keyboard is disabled when lock is requested, even if already locked
            bool keyboardDisabled = KeyboardHelper.DisableInput();
            
            // Prevent duplicate lock calls for other operations
            if (!isUnlocked)
            {
                AddDebugMessage($"Computer already locked, ensuring keyboard disabled: {keyboardDisabled}", "Security");
                // Still ensure UI is in locked state
                this.Show();
                this.Activate();
                this.BringToFront();
                this.TopMost = true;
                return;
            }

            isUnlocked = false;
            disableTaskManager();

            // Disable keyboard when locked (already called above, but log the result)
            AddDebugMessage($"Keyboard disabled: {keyboardDisabled}", "Security");

            // Stop browser monitoring and send final activity before clearing RFID
            _browserMonitorService?.StopMonitoring();
            
            // Clear the RFID UID when locking (so it can be used again)
            _browserMonitorService?.ClearRfidUid();

            // Notify server that computer is now locked (RFID can be reused)
            try
            {
                bool success = await _httpService.SetLockStatus(_currentIp, true);
                if (success)
                {
                    AddDebugMessage("Server notified: Computer locked, RFID released", "Server");
                }
                else
                {
                    AddDebugMessage("Failed to notify server of lock status", "Server Error");
                }
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Error notifying server: {ex.Message}", "Server Error");
            }

            AddDebugMessage("Computer locked", "Security");
            
            // Update UI - computer is LOCKED but still ONLINE
            state_lbl.Text = "Locked";
            con_lbl.Text = "Online";
            con_lbl.ForeColor = Color.Green;
            
            this.Show();
            this.Activate();
            this.BringToFront();
            this.TopMost = true;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            AddDebugMessage("Application FormClosing event triggered", "System");

            // Prevent closing if still unlocked (safety feature)
            if (isUnlocked)
            {
                AddDebugMessage("Cannot close application while unlocked", "Security");
                e.Cancel = true;
                return;
            }

            // Stop accepting new operations immediately
            _heartbeatTimer?.Stop();
            _browserMonitorService?.StopMonitoring();

            // Re-enable keyboard and mouse before closing (safety measure)
            KeyboardHelper.EnableInput();
            AddDebugMessage("Keyboard re-enabled on application close", "Security");

            // Send offline status BEFORE disposing services
            TrySendOfflineStatus(timeout: 3000).Wait(TimeSpan.FromSeconds(4));

            // Now clean up resources
            try
            {
                _webSocketService?.DisconnectAsync().Wait(TimeSpan.FromSeconds(2));
            }
            catch (Exception ex)
            {
                AddDebugMessage($"Error disconnecting WebSocket: {ex.Message}", "Shutdown");
            }

            _webSocketService?.Dispose();
            _httpService?.Dispose();
            _browserMonitorService?.Dispose();
            _heartbeatTimer?.Dispose();

            AddDebugMessage("Application shutdown complete", "System");
        }

        public void OnProcessExit(object sender, EventArgs e)
        {
            // This is a fallback in case Form1_FormClosing doesn't run
            // Examples: Task Manager force close, app crash, system shutdown
            AddDebugMessage("OnProcessExit event triggered (last resort)", "System");

            if (!_offlineStatusSent && _httpService != null)
            {
                try
                {
                    AddDebugMessage("Sending emergency offline status (ProcessExit)", "Shutdown");
                    TrySendOfflineStatus(timeout: 1000).Wait(TimeSpan.FromSeconds(2));
                }
                catch
                {
                    // Silently fail - app is already exiting anyway
                }
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer_lbl.Text = DateTime.Now.ToString("HH:mm:ss");
            EnsureFormFocus(); // Maintain form focus
        }

        // Enhanced key blocking with WndProc
        protected override void WndProc(ref Message m)
        {
            if (!isUnlocked)
            {
                // Block all keyboard input when locked
                const int WM_KEYDOWN = 0x0100;
                const int WM_KEYUP = 0x0101;
                const int WM_SYSKEYDOWN = 0x0104;
                const int WM_SYSKEYUP = 0x0105;

                if (m.Msg == WM_KEYDOWN || m.Msg == WM_KEYUP || m.Msg == WM_SYSKEYDOWN || m.Msg == WM_SYSKEYUP)
                {
                    Keys key = (Keys)(int)m.WParam;

                    // Allow ONLY Z, I, N keys to pass through (for Z+I+N exit)
                    if (key == Keys.Z || key == Keys.I || key == Keys.N)
                    {
                        // Allow Z, I, N to be processed normally
                    }
                    else
                    {
                        // Block ALL other keys
                        return; // Don't pass to base class - blocks the key completely
                    }
                }
            }

            base.WndProc(ref m);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Check for safe exit combination (Z + I + N) - works even when locked - NO DEBUG MESSAGES
            if (keyData == Keys.Z)
            {
                _zKeyPressed = true;
                CheckSafeExitCombination();
            }
            else if (keyData == Keys.I)
            {
                _iKeyPressed = true;
                CheckSafeExitCombination();
            }
            else if (keyData == Keys.N)
            {
                _nKeyPressed = true;
                CheckSafeExitCombination();
            }
            else
            {
                // Reset the combination if any other key is pressed
                ResetSafeExitCombination();
            }

            if (!isUnlocked)
            {
                // Block EVERYTHING when locked, except Z, I, N which are checked above

                // Block Alt+F4
                if (keyData == (Keys.Alt | Keys.F4))
                {
                    return true; // Block Alt+F4
                }

                // Block Alt+Tab
                if (keyData == (Keys.Alt | Keys.Tab))
                {
                    return true; // Block Alt+Tab
                }

                // Block Ctrl+Shift+Esc (Task Manager)
                if (keyData == (Keys.Control | Keys.Shift | Keys.Escape))
                {
                    return true; // Block Ctrl+Shift+Esc
                }

                // Block Ctrl+Alt+Del (hard to block but try)
                if (keyData == (Keys.Control | Keys.Alt | Keys.Delete))
                {
                    return true; // Block Ctrl+Alt+Del
                }

                // Block Windows key combinations
                if (keyData == (Keys.LWin | Keys.D))
                {
                    return true; // Block Win+D
                }

                if (keyData == (Keys.RWin | Keys.D))
                {
                    return true; // Block Win+D
                }

                if (keyData == (Keys.LWin | Keys.R))
                {
                    return true; // Block Win+R
                }

                if (keyData == (Keys.RWin | Keys.R))
                {
                    return true; // Block Win+R
                }

                if (keyData == (Keys.LWin | Keys.E))
                {
                    return true; // Block Win+E
                }

                if (keyData == (Keys.RWin | Keys.E))
                {
                    return true; // Block Win+E
                }

                if (keyData == (Keys.LWin | Keys.L))
                {
                    return true; // Block Win+L
                }

                if (keyData == (Keys.RWin | Keys.L))
                {
                    return true; // Block Win+L
                }

                if (keyData == (Keys.LWin | Keys.Tab))
                {
                    return true; // Block Win+Tab
                }

                if (keyData == (Keys.RWin | Keys.Tab))
                {
                    return true; // Block Win+Tab
                }

                // Block individual Windows keys
                if (keyData == Keys.LWin || keyData == Keys.RWin)
                {
                    return true; // Block Windows key
                }

                // Block Alt+Space (Window menu)
                if (keyData == (Keys.Alt | Keys.Space))
                {
                    return true; // Block Alt+Space
                }

                // Block Alt+Escape
                if (keyData == (Keys.Alt | Keys.Escape))
                {
                    return true; // Block Alt+Escape
                }

                // Block Alt+Enter
                if (keyData == (Keys.Alt | Keys.Enter))
                {
                    return true; // Block Alt+Enter
                }

                // Block Ctrl+Escape
                if (keyData == (Keys.Control | Keys.Escape))
                {
                    return true; // Block Ctrl+Escape
                }

                // Block any Alt combination
                if ((keyData & Keys.Alt) == Keys.Alt)
                {
                    return true; // Block all Alt combinations
                }

                // Block any Ctrl+Alt combination
                if ((keyData & (Keys.Control | Keys.Alt)) == (Keys.Control | Keys.Alt))
                {
                    return true; // Block all Ctrl+Alt combinations
                }

                // Block Tab key
                if (keyData == Keys.Tab)
                {
                    return true; // Block Tab
                }

                // Block Escape key
                if (keyData == Keys.Escape)
                {
                    return true; // Block Escape
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void CheckSafeExitCombination()
        {
            // If all three keys (Z, I, N) are pressed together
            if (_zKeyPressed && _iKeyPressed && _nKeyPressed)
            {
                // Silent exit - no debug messages
                // Re-enable Task Manager before exit
                SetTaskManager(true);

                // Force exit the application
                PerformSafeExit();
            }
        }

        private void ResetSafeExitCombination()
        {
            _zKeyPressed = false;
            _iKeyPressed = false;
            _nKeyPressed = false;
        }

        private void PerformSafeExit()
        {
            try
            {
                // Stop all timers
                _heartbeatTimer?.Stop();
                _heartbeatTimer?.Dispose();

                // Stop browser monitoring
                _browserMonitorService?.StopMonitoring();
                _browserMonitorService?.Dispose();

                // Disconnect WebSocket
                _webSocketService?.DisconnectAsync().Wait(2000);
                _webSocketService?.Dispose();

                // Try to set offline status (with timeout)
                Task.Run(async () =>
                {
                    try
                    {
                        await Task.WhenAny(
                            SetOnlineStatus(false),
                            Task.Delay(2000) // 2 second timeout
                        );
                    }
                    catch { }
                }).Wait(3000);

                // Dispose HTTP service
                _httpService?.Dispose();

                // Enable Task Manager
                SetTaskManager(true);

                // Silent exit - no debug messages
            }
            catch
            {
                // Silent fail - just exit
            }
            finally
            {
                // Force application exit
                Environment.Exit(0);
            }
        }

        // Form activation events to maintain focus
        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (!isUnlocked)
            {
                this.TopMost = true;
            }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!isUnlocked && this.Visible)
            {
                this.Activate();
            }
        }

        // Focus maintenance method
        private void EnsureFormFocus()
        {
            if (!isUnlocked && this.Visible)
            {
                if (!this.Focused)
                {
                    this.Focus();
                    this.BringToFront();
                }
            }
        }

        // Event handlers for UI elements
        private void Ip_lbl_Click(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void Pc_lbl_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void debug_lbl_Click(object sender, EventArgs e)
        {

        }
    }
}