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
        private bool _currentActivitySent = false; // Track if current activity has been sent to avoid redundancy
        private bool _isMonitoring = false; // Track monitoring state
        private DateTime _lastSendTime = DateTime.MinValue; // Debounce: prevent rapid sends
        private const int MIN_SEND_INTERVAL_SECONDS = 10; // Minimum seconds between sends
        private readonly object _monitorLock = new object(); // Prevent concurrent execution
        private bool _isProcessing = false; // Flag to prevent re-entry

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
            if (_isMonitoring) return; // Prevent duplicate monitoring
            
            _isMonitoring = true;
            _currentActivity = null;
            _currentActivityKey = null;
            _currentActivitySent = false;
            _lastSendTime = DateTime.MinValue; // Reset debounce on start
            
            _monitorTimer = new System.Timers.Timer(5000); // Check every 5 seconds (reduced frequency)
            _monitorTimer.Elapsed += async (s, e) => await MonitorBrowserActivity();
            _monitorTimer.AutoReset = true;
            _monitorTimer.Start();
            
            Console.WriteLine("[BrowserMonitor] Monitoring started (5s interval, 10s debounce)");
        }

        public void StopMonitoring()
        {
            if (!_isMonitoring) return;
            
            _isMonitoring = false;
            _monitorTimer?.Stop();
            _monitorTimer?.Dispose();
            _monitorTimer = null;

            // Send final activity with accumulated duration when stopping (e.g., when locked)
            SendFinalActivityAsync().Wait(TimeSpan.FromSeconds(2));
        }

        /// <summary>
        /// Send the final activity with accumulated duration (called when locking or switching away)
        /// </summary>
        private async Task SendFinalActivityAsync()
        {
            if (_currentActivity != null)
            {
                // Calculate final duration
                _currentActivity.Duration = DateTime.Now - _activityStartTime;
                
                if (_currentActivity.Duration > TimeSpan.Zero)
                {
                    Console.WriteLine($"[BrowserMonitor] Sending final activity on stop: '{_currentActivityKey}' with duration: {_currentActivity.Duration.TotalSeconds:F1}s");
                    await SendActivityToServer(_currentActivity);
                }
                
                // Clear current activity
                _currentActivity = null;
                _currentActivityKey = null;
                _currentActivitySent = false;
            }
        }

        private async Task MonitorBrowserActivity()
        {
            // Prevent re-entry - if already processing, skip this tick
            lock (_monitorLock)
            {
                if (_isProcessing || !_isMonitoring)
                {
                    return;
                }
                _isProcessing = true;
            }

            try
            {
                // Get the active window
                IntPtr handle = GetForegroundWindow();
                if (handle == IntPtr.Zero)
                {
                    return; // No window, just skip
                }

                // Get the window title
                const int nChars = 256;
                System.Text.StringBuilder Buff = new System.Text.StringBuilder(nChars);
                if (GetWindowText(handle, Buff, nChars) <= 0)
                {
                    return;
                }

                string windowTitle = Buff.ToString();

                // Check if it's a browser window by process name (more reliable)
                string processName = GetProcessName(handle);
                if (!IsBrowserProcess(processName))
                {
                    return; // Not a browser, skip entirely
                }

                string browserName = GetBrowserName(processName);
                
                // Extract the SITE NAME (not the full title) for tracking
                string siteName = ExtractSiteNameFromTitle(windowTitle);
                
                // Normalize the key - this is crucial to avoid duplicates
                string activityKey = $"{browserName}|{siteName}".ToLowerInvariant().Trim();

                // === KEY FIX: Only track, NEVER send on every tick ===
                
                // If same site, just update duration - NO SENDING
                if (_currentActivityKey == activityKey)
                {
                    if (_currentActivity != null)
                    {
                        _currentActivity.Duration = DateTime.Now - _activityStartTime;
                    }
                    return; // Same site, do nothing else
                }

                // === NEW SITE DETECTED ===
                
                // First, check global debounce - prevent any send within 10 seconds
                double secondsSinceLastSend = (DateTime.Now - _lastSendTime).TotalSeconds;
                if (_lastSendTime != DateTime.MinValue && secondsSinceLastSend < MIN_SEND_INTERVAL_SECONDS)
                {
                    // Too soon since last send - update key but DON'T send
                    Console.WriteLine($"[BrowserMonitor] Debounce active ({secondsSinceLastSend:F0}s < {MIN_SEND_INTERVAL_SECONDS}s), tracking '{siteName}' without sending");
                    
                    // Still update tracking so we know what site user is on
                    _currentActivityKey = activityKey;
                    _activityStartTime = DateTime.Now;
                    _currentActivity = new BrowserActivity
                    {
                        IpAddress = _ipAddress,
                        Url = siteName,
                        Title = windowTitle,
                        Browser = browserName,
                        Duration = TimeSpan.Zero,
                        RfidUid = _currentRfidUid
                    };
                    _currentActivitySent = false; // Mark as not sent
                    return;
                }

                // Debounce passed - we can send
                Console.WriteLine($"[BrowserMonitor] Site changed: '{_currentActivityKey ?? "NONE"}' -> '{activityKey}'");

                // Create new activity and send it
                _currentActivity = new BrowserActivity
                {
                    IpAddress = _ipAddress,
                    Url = siteName,
                    Title = windowTitle,
                    Browser = browserName,
                    Duration = TimeSpan.Zero,
                    RfidUid = _currentRfidUid
                };
                _activityStartTime = DateTime.Now;
                _currentActivityKey = activityKey;

                // Send ONLY the new activity (not the previous one)
                Console.WriteLine($"[BrowserMonitor] Sending: '{siteName}'");
                await SendActivityToServer(_currentActivity);
                _currentActivitySent = true;
                _lastSendTime = DateTime.Now;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BrowserMonitor] Error: {ex.Message}");
            }
            finally
            {
                lock (_monitorLock)
                {
                    _isProcessing = false;
                }
            }
        }

        /// <summary>
        /// Check if process is a browser (more reliable than title matching)
        /// </summary>
        private bool IsBrowserProcess(string processName)
        {
            if (string.IsNullOrEmpty(processName)) return false;
            
            string[] browserProcesses = { "chrome", "firefox", "msedge", "iexplore", "opera", "safari", "brave" };
            string lowerName = processName.ToLowerInvariant();
            
            return browserProcesses.Any(bp => lowerName.Contains(bp));
        }

        /// <summary>
        /// Send the previous activity with accumulated duration if it exists
        /// </summary>
        private async Task SendPreviousActivityIfExists()
        {
            if (_currentActivity != null)
            {
                // Update final duration
                _currentActivity.Duration = DateTime.Now - _activityStartTime;
                
                // Only send if there's meaningful duration (more than 1 second)
                if (_currentActivity.Duration.TotalSeconds > 1)
                {
                    Console.WriteLine($"[BrowserMonitor] Sending activity with duration: {_currentActivity.Duration.TotalSeconds:F1}s, RFID: '{_currentActivity.RfidUid ?? "NULL"}'");
                    await SendActivityToServer(_currentActivity);
                }
            }
        }

        /// <summary>
        /// Reset current activity tracking
        /// </summary>
        private void ResetCurrentActivity()
        {
            _currentActivityKey = null;
            _currentActivity = null;
            _currentActivitySent = false;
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

        /// <summary>
        /// Extract just the SITE NAME from window title to avoid tracking every page change
        /// Examples:
        /// - "Video Title - YouTube" → "YouTube"
        /// - "Search results - Google Search" → "Google"
        /// - "Facebook - Home" → "Facebook"
        /// - "New Tab - Google Chrome" → "NewTab"
        /// </summary>
        private string ExtractSiteNameFromTitle(string title)
        {
            if (string.IsNullOrEmpty(title)) return "Unknown";

            try
            {
                string lowerTitle = title.ToLowerInvariant();
                
                // Known sites - return consistent names regardless of page title
                if (lowerTitle.Contains("youtube")) return "YouTube";
                if (lowerTitle.Contains("facebook")) return "Facebook";
                if (lowerTitle.Contains("twitter") || lowerTitle.Contains("x.com")) return "Twitter";
                if (lowerTitle.Contains("instagram")) return "Instagram";
                if (lowerTitle.Contains("tiktok")) return "TikTok";
                if (lowerTitle.Contains("reddit")) return "Reddit";
                if (lowerTitle.Contains("netflix")) return "Netflix";
                if (lowerTitle.Contains("amazon")) return "Amazon";
                if (lowerTitle.Contains("ebay")) return "eBay";
                if (lowerTitle.Contains("linkedin")) return "LinkedIn";
                if (lowerTitle.Contains("pinterest")) return "Pinterest";
                if (lowerTitle.Contains("twitch")) return "Twitch";
                if (lowerTitle.Contains("discord")) return "Discord";
                if (lowerTitle.Contains("spotify")) return "Spotify";
                if (lowerTitle.Contains("github")) return "GitHub";
                if (lowerTitle.Contains("stackoverflow")) return "StackOverflow";
                if (lowerTitle.Contains("wikipedia")) return "Wikipedia";
                if (lowerTitle.Contains("google.com") || lowerTitle.Contains("google search")) return "Google";
                if (lowerTitle.Contains("bing.com") || lowerTitle.Contains("bing search")) return "Bing";
                if (lowerTitle.Contains("yahoo")) return "Yahoo";
                if (lowerTitle.Contains("gmail")) return "Gmail";
                if (lowerTitle.Contains("outlook")) return "Outlook";
                if (lowerTitle.Contains("hotmail")) return "Hotmail";
                
                // If URL is in title, extract domain
                if (title.Contains("http://") || title.Contains("https://"))
                {
                    return ExtractDomainFromUrl(title);
                }

                // Try to get the last part after separator (usually site name)
                string[] separators = { " - ", " | ", " — ", " – " };
                foreach (var separator in separators)
                {
                    if (title.Contains(separator))
                    {
                        var parts = title.Split(new[] { separator }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            string siteName = parts[parts.Length - 1].Trim();
                            siteName = RemoveBrowserSuffix(siteName);
                            
                            if (!string.IsNullOrEmpty(siteName) && siteName.Length > 1)
                            {
                                // Normalize to avoid slight variations
                                return siteName.Trim();
                            }
                        }
                    }
                }

                // Fallback: use cleaned title (limited length)
                string cleaned = RemoveBrowserSuffix(title).Trim();
                if (cleaned.Length > 30) cleaned = cleaned.Substring(0, 30);
                return cleaned;
            }
            catch
            {
                return "Unknown";
            }
        }

        /// <summary>
        /// Remove browser name suffix from title
        /// </summary>
        private string RemoveBrowserSuffix(string text)
        {
            string[] browserSuffixes = {
                " - Google Chrome", " - Mozilla Firefox", " - Microsoft Edge",
                " - Chrome", " - Firefox", " - Edge", " - Opera", " - Brave",
                " – Google Chrome", " – Mozilla Firefox", " – Microsoft Edge"
            };

            foreach (var suffix in browserSuffixes)
            {
                if (text.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    return text.Substring(0, text.Length - suffix.Length);
                }
            }

            return text;
        }

        /// <summary>
        /// Extract domain from URL
        /// </summary>
        private string ExtractDomainFromUrl(string text)
        {
            try
            {
                int startIndex = text.IndexOf("://");
                if (startIndex >= 0)
                {
                    startIndex += 3; // Skip "://"
                    int endIndex = text.IndexOfAny(new[] { '/', ' ', '?' }, startIndex);
                    if (endIndex > startIndex)
                    {
                        return text.Substring(startIndex, endIndex - startIndex);
                    }
                    else if (startIndex < text.Length)
                    {
                        return text.Substring(startIndex);
                    }
                }
            }
            catch { }
            
            return "Unknown";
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
