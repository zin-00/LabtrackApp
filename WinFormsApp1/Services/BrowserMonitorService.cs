using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using WinFormsApp1.Model;

namespace WinFormsApp1.Service
{
    public class BrowserMonitorService : IDisposable
    {
        private readonly HttpService _httpService;
        private readonly string _ipAddress;
        private System.Timers.Timer _monitorTimer;
        private string _currentActivityKey = null;
        private BrowserActivity _currentActivity = null;
        private bool _disposed = false;
        private string _currentRfidUid = null;
        private DateTime _activityStartTime = DateTime.MinValue; // Track when activity started

        // Import Windows API functions for getting window titles
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder text, int count);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        public BrowserMonitorService(HttpService httpService, string ipAddress)
        {
            _httpService = httpService;
            _ipAddress = ipAddress;
        }

        public void SetRfidUid(string rfidUid)
        {
            _currentRfidUid = rfidUid;
            Console.WriteLine($"[BrowserMonitor] RFID UID set to: '{rfidUid ?? "NULL"}'");
            
            if (string.IsNullOrEmpty(rfidUid))
            {
                Console.WriteLine("[BrowserMonitor] ⚠️ WARNING: RFID UID is NULL or EMPTY!");
            }
        }

        public void ClearRfidUid()
        {
            _currentRfidUid = null;
            Console.WriteLine("RFID UID cleared");
        }

        public void StartMonitoring()
        {
            _monitorTimer = new System.Timers.Timer(1000); // Check every 1 second for changes (faster detection)
            _monitorTimer.Elapsed += async (s, e) => await MonitorBrowserActivity();
            _monitorTimer.AutoReset = true;
            _monitorTimer.Start();
        }

        public void StopMonitoring()
        {
            _monitorTimer?.Stop();
            _monitorTimer?.Dispose();
            _monitorTimer = null;
        }

        private async Task MonitorBrowserActivity()
        {
            try
            {
                // Get the active window
                IntPtr handle = GetForegroundWindow();
                if (handle == IntPtr.Zero)
                {
                    // No active window, reset current activity
                    _currentActivityKey = null;
                    _currentActivity = null;
                    return;
                }

                // Get the window title
                const int nChars = 256;
                System.Text.StringBuilder Buff = new System.Text.StringBuilder(nChars);
                if (GetWindowText(handle, Buff, nChars) > 0)
                {
                    string windowTitle = Buff.ToString();

                    // Check if it's a browser window
                    if (IsBrowserWindow(windowTitle))
                    {
                        string processName = GetProcessName(handle);
                        string browserName = GetBrowserName(processName);
                        string url = ExtractUrlFromTitle(windowTitle);

                        // Key for tracking activity
                        string activityKey = $"{browserName}-{url}";

                        // Check if the website has changed
                        if (_currentActivityKey != activityKey)
                        {
                            Console.WriteLine($"[BrowserMonitor] Website changed from '{_currentActivityKey ?? "NONE"}' to '{activityKey}'");
                            
                            // Send the previous activity if it exists
                            if (_currentActivity != null && _currentActivity.Duration > TimeSpan.Zero)
                            {
                                Console.WriteLine($"[BrowserMonitor] Sending previous activity with RFID: '{_currentActivity.RfidUid ?? "NULL"}', Duration: {_currentActivity.Duration.TotalSeconds}s");
                                await SendActivityToServer(_currentActivity);
                            }

                            // Create new activity for the new website
                            _currentActivity = new BrowserActivity
                            {
                                IpAddress = _ipAddress,
                                Url = url,
                                Title = windowTitle,
                                Browser = browserName,
                                Duration = TimeSpan.Zero, // Start with zero, we'll track elapsed time
                                RfidUid = _currentRfidUid // Include the RFID UID
                            };

                            _activityStartTime = DateTime.Now; // Mark when activity started
                            _currentActivityKey = activityKey;

                            Console.WriteLine($"[BrowserMonitor] New activity created: '{activityKey}' with RFID: '{_currentRfidUid ?? "NULL"}'");
                            
                            // Send the new activity immediately
                            await SendActivityToServer(_currentActivity);
                        }
                        else if (_currentActivity != null)
                        {
                            // Same website - update duration based on elapsed time, don't send
                            _currentActivity.Duration = DateTime.Now - _activityStartTime;
                        }
                    }
                    else
                    {
                        // Not a browser window, send final activity if exists and reset
                        if (_currentActivity != null && _currentActivity.Duration > TimeSpan.Zero)
                        {
                            Console.WriteLine($"[BrowserMonitor] Non-browser window detected, sending final activity with duration: {_currentActivity.Duration.TotalSeconds}s");
                            await SendActivityToServer(_currentActivity);
                        }
                        _currentActivityKey = null;
                        _currentActivity = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Browser monitoring error: {ex.Message}");
            }
        }

        private async Task SendActivityToServer(BrowserActivity activity)
        {
            try
            {
                bool success = await _httpService.SendBrowserActivity(activity);
                if (!success)
                {
                    Console.WriteLine("Failed to send browser activity to server");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending browser activity: {ex.Message}");
            }
        }

        private bool IsBrowserWindow(string windowTitle)
        {
            if (string.IsNullOrEmpty(windowTitle)) return false;

            string[] browserIndicators = {
                "chrome", "firefox", "edge", "internet explorer", "safari", "opera", "brave",
                " - google chrome", " - mozilla firefox", " - microsoft edge",
                "http://", "https://", "www."
            };

            return browserIndicators.Any(indicator =>
                windowTitle.ToLower().Contains(indicator));
        }

        private string GetProcessName(IntPtr windowHandle)
        {
            try
            {
                uint processId;
                GetWindowThreadProcessId(windowHandle, out processId);

                Process process = Process.GetProcessById((int)processId);
                return process.ProcessName;
            }
            catch
            {
                return "unknown";
            }
        }

        private string GetBrowserName(string processName)
        {
            if (string.IsNullOrEmpty(processName)) return "Unknown Browser";

            return processName.ToLower() switch
            {
                var name when name.Contains("chrome") => "Chrome",
                var name when name.Contains("firefox") => "Firefox",
                var name when name.Contains("msedge") => "Edge",
                var name when name.Contains("iexplore") => "Internet Explorer",
                var name when name.Contains("opera") => "Opera",
                var name when name.Contains("safari") => "Safari",
                var name when name.Contains("brave") => "Brave",
                _ => "Unknown Browser"
            };
        }

        private string ExtractUrlFromTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return "Unknown URL";

            try
            {
                if (title.Contains("http://") || title.Contains("https://"))
                {
                    int httpIndex = title.IndexOf("http://");
                    if (httpIndex == -1) httpIndex = title.IndexOf("https://");

                    if (httpIndex >= 0)
                    {
                        string urlPart = title.Substring(httpIndex);
                        int endIndex = urlPart.IndexOfAny(new[] { ' ', '-', '|' });
                        if (endIndex > 0)
                        {
                            return urlPart.Substring(0, endIndex);
                        }
                        return urlPart;
                    }
                }

                return title.Length > 100 ? title.Substring(0, 100) + "..." : title;
            }
            catch
            {
                return "Error extracting URL";
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                StopMonitoring();
                _disposed = true;
            }
        }
    }
}
