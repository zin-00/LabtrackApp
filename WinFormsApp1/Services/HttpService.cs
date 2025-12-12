using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Model;

namespace WinFormsApp1.Service
{
    public class HttpService : IDisposable
    {
        private readonly HttpClient _client;
        private readonly string _serverUrl;
        private bool _disposed = false;

        // Add event for debugging
        public event EventHandler<string> DebugMessage;

        public HttpService(string serverUrl)
        {
            _serverUrl = serverUrl;
            _client = CreateHttpClient();
        }

        private HttpClient CreateHttpClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            // Add User-Agent header
            client.DefaultRequestHeaders.UserAgent.ParseAdd("BrowserMonitor/1.0");

            return client;
        }

        private void OnDebugMessage(string message)
        {
            DebugMessage?.Invoke(this, message);
        }

        public async Task<bool> SendHeartbeat(string ipAddress)
        {
            try
            {
                string url = $"{_serverUrl}/api/heartbeat/{ipAddress}";
                //OnDebugMessage($"Sending heartbeat to: {url}");

                var response = await _client.PostAsync(url, null);
                OnDebugMessage($"Heartbeat response: {response.StatusCode}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Heartbeat error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SetOnlineStatus(string ipAddress, bool isOnline)
        {
            try
            {
                string url = $"{_serverUrl}/api/pc-{(isOnline ? "online" : "offline")}/{ipAddress}";
                //OnDebugMessage($"Setting online status to: {isOnline} at {url}");

                var response = await _client.PostAsync(url, null);
                OnDebugMessage($"Online status response: {response.StatusCode}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Online status error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Set lock status on server - when locked, RFID can be used again
        /// </summary>
        public async Task<bool> SetLockStatus(string ipAddress, bool isLocked)
        {
            try
            {
                string url = $"{_serverUrl}/api/pc-{(isLocked ? "lock" : "unlock")}/{ipAddress}";
                OnDebugMessage($"Setting lock status to: {(isLocked ? "locked" : "unlocked")} at {url}");

                var response = await _client.PostAsync(url, null);
                OnDebugMessage($"Lock status response: {response.StatusCode}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Lock status error: {ex.Message}");
                return false;
            }
        }

        public async Task<ComputerStatus> GetComputerStatus(string ipAddress)
        {
            try
            {
                var url = $"{_serverUrl}/api/computer/status/{ipAddress}";
                //OnDebugMessage($"Getting computer status from: {url}");

                var response = await _client.GetAsync(url);
                OnDebugMessage($"Computer status response: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    //OnDebugMessage($"Computer status data: {json}");
                    return JsonConvert.DeserializeObject<ComputerStatus>(json);
                }
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Computer status error: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> RegisterComputer(ComputerStatus computer)
        {
            try
            {
                var url = $"{_serverUrl}/api/computer/register";
                //OnDebugMessage($"Registering computer at: {url}");

                var registrationData = new
                {
                    ip_address = computer.IpAddress,
                    mac_address = computer.MacAddress,
                    computer_number = computer.ComputerNumber,
                    status = computer.Status,
                    is_online = computer.IsOnline,
                    is_lock = computer.IsLocked,
                };

                var json = JsonConvert.SerializeObject(registrationData);
                //OnDebugMessage($"Registration data: {json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                //OnDebugMessage($"Registration response: {response.StatusCode}, Content: {responseContent}");

                return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.Conflict;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Registration error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendBrowserActivity(BrowserActivity activity)
        {
            try
            {
                var url = $"{_serverUrl}/api/browser-activity";
                //OnDebugMessage($"Sending browser activity to: {url}");

                if (string.IsNullOrEmpty(activity.IpAddress))
                {
                    OnDebugMessage("Error: IP Address is null or empty");
                    return false;
                }

                // Convert Duration to "hh:mm:ss"
                string durationString = activity.Duration.ToString(@"hh\:mm\:ss");

                // Log RFID UID status
                //OnDebugMessage($"Activity RFID UID: '{activity.RfidUid ?? "NULL"}'");
                
                if (string.IsNullOrEmpty(activity.RfidUid))
                {
                    OnDebugMessage("⚠️ WARNING: Sending browser activity WITHOUT rfid_uid!");
                }

                var activityData = new
                {
                    ip_address = activity.IpAddress?.Trim(),
                    url = string.IsNullOrEmpty(activity.Url) ? null : activity.Url.Trim(),
                    title = string.IsNullOrEmpty(activity.Title) ? null : activity.Title.Trim(),
                    browser = string.IsNullOrEmpty(activity.Browser) ? null : activity.Browser.Trim(),
                    duration = durationString,
                    rfid_uid = string.IsNullOrEmpty(activity.RfidUid) ? null : activity.RfidUid.Trim() // Include RFID UID
                };

                var json = JsonConvert.SerializeObject(activityData, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Include,
                    Formatting = Formatting.Indented // Make it readable
                });

                //OnDebugMessage($"Browser activity JSON:\n{json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await _client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                OnDebugMessage($"Browser activity response: {response.StatusCode}");
                OnDebugMessage($"Response content: {responseContent}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Browser activity error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CheckBrowserActivityEndpoint()
        {
            try
            {
                var url = $"{_serverUrl}/api/browser-activity";
                //OnDebugMessage($"Checking browser activity endpoint: {url}");

                // Send a HEAD request to check if the endpoint exists
                var request = new HttpRequestMessage(HttpMethod.Head, url);
                var response = await _client.SendAsync(request);

                OnDebugMessage($"Browser activity endpoint check: {response.StatusCode}");
                return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed;
            }
            catch (Exception ex)
            {
                OnDebugMessage($"Browser activity endpoint check failed: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _client?.Dispose();
                _disposed = true;
            }
        }
    }
}