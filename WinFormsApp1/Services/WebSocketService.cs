using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WinFormsApp1.Model;
using System.Diagnostics;

namespace WinFormsApp1.Service
{
    public class WebSocketService : IDisposable
    {
        private ClientWebSocket _webSocket;
        private readonly CancellationTokenSource _cancellationTokenSource = new();
        private readonly string _reverbUrl;
        private readonly string _reverbKey;
        private bool _isDisposed = false;
        private DateTime? _firstConnectionAttempt = null;
        private readonly TimeSpan _reconnectionTimeout = TimeSpan.FromMinutes(5);

        public event EventHandler<WebSocketMessage> MessageReceived;
        public event EventHandler<string> ConnectionStatusChanged;

        public WebSocketService(string reverbUrl, string reverbKey)
        {
            _reverbUrl = reverbUrl;
            _reverbKey = reverbKey;
        }

        public bool IsConnected => _webSocket?.State == WebSocketState.Open;

        private void Log(string message)
        {
            // Log to VS Output window, Console, and UI hook
            Debug.WriteLine(message);
            Console.WriteLine(message);
            OnConnectionStatusChanged(message);
        }

        public async Task ConnectAsync(string ipAddress)
        {
            if (_webSocket != null && _webSocket.State == WebSocketState.Open)
            {
                await DisconnectAsync();
            }

            // Track first connection attempt
            if (_firstConnectionAttempt == null)
            {
                _firstConnectionAttempt = DateTime.Now;
            }

            _webSocket = new ClientWebSocket();
            var uri = new Uri($"{_reverbUrl}/app/{_reverbKey}?protocol=7&client=desktop");

            try
            {
                await _webSocket.ConnectAsync(uri, _cancellationTokenSource.Token);
                Log("Connected");
                
                // Reset the timeout timer on successful connection
                _firstConnectionAttempt = null;

                // Subscribe to channels - includes main-channel for MainEvent broadcasts
                var channels = new[] { "computer", "main-channel", $"computer-status.{ipAddress}" };
                foreach (var channel in channels)
                {
                    await SubscribeToChannel(channel);
                }

                _ = Task.Run(() => ListenForMessagesAsync(ipAddress));
            }
            catch (Exception ex)
            {
                Log($"Connection failed: {ex.Message}");
                
                // Check if 5 minutes have passed since first connection attempt
                if (_firstConnectionAttempt.HasValue && 
                    (DateTime.Now - _firstConnectionAttempt.Value) >= _reconnectionTimeout)
                {
                    Log("Reconnection timeout: Failed to connect after 5 minutes");
                    _firstConnectionAttempt = null; // Reset for potential future attempts
                    return;
                }
                
                // Attempt to reconnect after a delay
                await Task.Delay(5000);
                if (!_isDisposed)
                {
                    await ConnectAsync(ipAddress);
                }
            }
        }

        private async Task SubscribeToChannel(string channel)
        {
            var message = new
            {
                @event = "pusher:subscribe",
                data = new { channel }
            };

            await SendMessageAsync(JsonConvert.SerializeObject(message));
        }

        private async Task ListenForMessagesAsync(string ipAddress)
        {
            var buffer = new byte[4096];

            while (_webSocket?.State == WebSocketState.Open &&
                  !_cancellationTokenSource.Token.IsCancellationRequested &&
                  !_isDisposed)
            {
                try
                {
                    var result = await _webSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer),
                        _cancellationTokenSource.Token);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _webSocket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            string.Empty,
                            CancellationToken.None);
                        break;
                    }

                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    ProcessMessage(message);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Log($"Error: {ex.Message}");
                    if (!_isDisposed)
                    {
                        // Set the first connection attempt time if not already set
                        if (_firstConnectionAttempt == null)
                        {
                            _firstConnectionAttempt = DateTime.Now;
                        }
                        
                        // Check if 5 minutes have passed since first connection attempt
                        if ((DateTime.Now - _firstConnectionAttempt.Value) >= _reconnectionTimeout)
                        {
                            Log("Reconnection timeout: Failed to reconnect after 5 minutes");
                            _firstConnectionAttempt = null; // Reset for potential future attempts
                            break;
                        }
                        
                        await Task.Delay(5000);
                        // Attempt to reconnect
                        await ConnectAsync(ipAddress);
                    }
                }
            }
        }

        private void ProcessMessage(string message)
        {
            try
            {
                // Log the raw message received to VS Output, Console, and UI
                //Log("=================================================");
                //Log("[WebSocket] RAW MESSAGE RECEIVED:");
                //Log(message);
                //Log("=================================================");
                
                var json = JObject.Parse(message);
                var eventName = json["event"]?.ToString();
                
                Log($"[WebSocket] EVENT NAME: {eventName}");

                // Handle Pusher connection events
                if (eventName == "pusher:connection_established")
                {
                    Log("[WebSocket] Pusher connection established");
                    return;
                }

                if (eventName == "pusher_internal:subscription_succeeded")
                {
                    var channel = json["channel"]?.ToString();
                    Log($"[WebSocket] Subscribed to channel: {channel}");
                    return;
                }

                var data = json["data"];
                
                // Log the data field
                Log($"[WebSocket] DATA FIELD TYPE: {data?.Type}");
                Log($"[WebSocket] DATA FIELD VALUE: {data?.ToString()}");

                // If "data" is string, parse again
                if (data is JValue && data.Type == JTokenType.String)
                {
                    try
                    {
                        Log("[WebSocket] Parsing data as JSON string...");
                        
                        data = JObject.Parse(data.ToString());
                        
                        Log($"[WebSocket] PARSED DATA:\n{data.ToString(Formatting.Indented)}");
                    }
                    catch (Exception parseEx)
                    {
                        Log($"[WebSocket] Failed to parse data: {parseEx.Message}");
                        // If parsing fails, keep the original data
                    }
                }

                // Log if rfid_uid exists in data
                if (data != null && data is JObject dataObj)
                {
                    var rfidUid = dataObj["rfid_uid"]?.ToString();
                    Log($"[WebSocket] RFID_UID IN DATA: '{rfidUid ?? "NULL"}'");
                    
                    // Log all fields in data
                    var sb = new StringBuilder();
                    sb.AppendLine("[WebSocket] ALL DATA FIELDS:");
                    foreach (var prop in dataObj.Properties())
                    {
                        sb.AppendLine($"  - {prop.Name}: {prop.Value}");
                    }
                    Log(sb.ToString());
                }

                var webSocketMessage = new WebSocketMessage
                {
                    Event = eventName,
                    Data = data,
                    Channel = json["channel"]?.ToString()
                };

                Log($"[WebSocket] Invoking MessageReceived event for: {eventName}");
                MessageReceived?.Invoke(this, webSocketMessage);
            }
            catch (Exception ex)
            {
                Log($"[WebSocket] Message processing error: {ex.Message}");
                Log($"[WebSocket] Stack trace: {ex.StackTrace}");
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (_webSocket?.State == WebSocketState.Open && !_isDisposed)
            {
                try
                {
                    var bytes = Encoding.UTF8.GetBytes(message);
                    await _webSocket.SendAsync(
                        new ArraySegment<byte>(bytes),
                        WebSocketMessageType.Text,
                        true,
                        _cancellationTokenSource.Token);
                }
                catch (Exception ex)
                {
                    Log($"Send error: {ex.Message}");
                }
            }
        }

        public async Task DisconnectAsync()
        {
            if (_webSocket?.State == WebSocketState.Open)
            {
                try
                {
                    // Use a timeout to prevent hanging during shutdown
                    var closeTask = _webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        CancellationToken.None);
                    
                    // Wait max 2 seconds for close to complete
                    await Task.WhenAny(closeTask, Task.Delay(2000));
                }
                catch
                {
                    // Ignore errors during closing
                }
            }
            _webSocket?.Dispose();
            _webSocket = null;
        }

        public void Dispose()
        {
            _isDisposed = true;
            _cancellationTokenSource.Cancel();
            
            try
            {
                // Try async disconnect with timeout, but don't block forever
                DisconnectAsync().Wait(TimeSpan.FromSeconds(3));
            }
            catch
            {
                // Ignore errors during disposal
            }
            
            _cancellationTokenSource.Dispose();
        }

        private void OnConnectionStatusChanged(string status)
        {
            ConnectionStatusChanged?.Invoke(this, status);
        }
    }
}