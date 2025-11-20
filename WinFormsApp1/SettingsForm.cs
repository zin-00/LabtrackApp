using System;
using System.Windows.Forms;
using WinFormsApp1.Config;
using System.Net.WebSockets;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public partial class SettingsForm : Form
    {
        private AppSettings _settings;
        private int _validationAttempts = 0;
        private const int MAX_VALIDATION_ATTEMPTS = 3;

        public SettingsForm(AppSettings settings)
        {
            _settings = settings;
            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.Text = "LabTrack Settings";
            this.Size = new System.Drawing.Size(550, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ServerUrl Label
            var serverLabel = new Label
            {
                Text = "Server URL:",
                Location = new System.Drawing.Point(10, 20),
                Size = new System.Drawing.Size(100, 20)
            };
            this.Controls.Add(serverLabel);

            // ServerUrl TextBox
            serverUrlTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 20),
                Size = new System.Drawing.Size(350, 25),
                Text = _settings.ServerUrl
            };
            this.Controls.Add(serverUrlTextBox);

            // ReverbUrl Label
            var reverbUrlLabel = new Label
            {
                Text = "Reverb URL:",
                Location = new System.Drawing.Point(10, 60),
                Size = new System.Drawing.Size(100, 20)
            };
            this.Controls.Add(reverbUrlLabel);

            // ReverbUrl TextBox
            reverbUrlTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 60),
                Size = new System.Drawing.Size(350, 25),
                Text = _settings.ReverbUrl
            };
            this.Controls.Add(reverbUrlTextBox);

            // ReverbKey Label
            var reverbKeyLabel = new Label
            {
                Text = "Reverb Key:",
                Location = new System.Drawing.Point(10, 100),
                Size = new System.Drawing.Size(100, 20)
            };
            this.Controls.Add(reverbKeyLabel);

            // ReverbKey TextBox
            reverbKeyTextBox = new TextBox
            {
                Location = new System.Drawing.Point(120, 100),
                Size = new System.Drawing.Size(350, 25),
                Text = _settings.ReverbKey
            };
            this.Controls.Add(reverbKeyTextBox);

            // Status Label for validation feedback
            statusLabel = new Label
            {
                Text = "",
                Location = new System.Drawing.Point(10, 140),
                Size = new System.Drawing.Size(460, 50),
                AutoSize = false,
                ForeColor = System.Drawing.Color.Red,
                Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Regular)
            };
            this.Controls.Add(statusLabel);

            // Save Button
            var saveButton = new Button
            {
                Text = "Test & Save",
                Location = new System.Drawing.Point(200, 200),
                Size = new System.Drawing.Size(120, 35)
            };
            saveButton.Click += SaveButton_Click;
            this.Controls.Add(saveButton);

            // Cancel Button
            var cancelButton = new Button
            {
                Text = "Cancel",
                Location = new System.Drawing.Point(330, 200),
                Size = new System.Drawing.Size(100, 35),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(cancelButton);
        }

        private TextBox serverUrlTextBox;
        private TextBox reverbUrlTextBox;
        private TextBox reverbKeyTextBox;
        private Label statusLabel;

        private void LoadSettings()
        {
            serverUrlTextBox.Text = _settings.ServerUrl;
            reverbUrlTextBox.Text = _settings.ReverbUrl;
            reverbKeyTextBox.Text = _settings.ReverbKey;
            statusLabel.Text = "";
            _validationAttempts = 0;
        }

        private async void SaveButton_Click(object sender, EventArgs e)
        {
            _validationAttempts++;

            // Validate inputs are not empty
            if (string.IsNullOrWhiteSpace(serverUrlTextBox.Text) ||
                string.IsNullOrWhiteSpace(reverbUrlTextBox.Text) ||
                string.IsNullOrWhiteSpace(reverbKeyTextBox.Text))
            {
                statusLabel.ForeColor = System.Drawing.Color.Red;
                statusLabel.Text = "? All fields are required. Please fill in all settings.";
                return;
            }

            // Validate URL formats
            if (!IsValidUrl(serverUrlTextBox.Text))
            {
                statusLabel.ForeColor = System.Drawing.Color.Red;
                statusLabel.Text = "? Invalid Server URL format. Expected: http://... or https://...";
                return;
            }

            if (!IsValidUrl(reverbUrlTextBox.Text))
            {
                statusLabel.ForeColor = System.Drawing.Color.Red;
                statusLabel.Text = "? Invalid Reverb URL format. Expected: ws://... or wss://...";
                return;
            }

            // Test the connection
            statusLabel.ForeColor = System.Drawing.Color.Orange;
            statusLabel.Text = "? Testing connection...";

            bool connectionValid = await TestConnections();

            if (!connectionValid)
            {
                if (_validationAttempts >= MAX_VALIDATION_ATTEMPTS)
                {
                    statusLabel.ForeColor = System.Drawing.Color.Red;
                    statusLabel.Text = $"? Connection failed after {MAX_VALIDATION_ATTEMPTS} attempts. Please verify your settings and try again.";
                    _validationAttempts = 0;
                    return;
                }

                statusLabel.ForeColor = System.Drawing.Color.Red;
                statusLabel.Text = $"? Connection test failed. Please check your URLs.\n\nAttempt {_validationAttempts}/{MAX_VALIDATION_ATTEMPTS}";
                return;
            }

            // Connection successful - save settings
            statusLabel.ForeColor = System.Drawing.Color.Green;
            statusLabel.Text = "? Connection successful! Saving settings...";

            _settings.ServerUrl = serverUrlTextBox.Text.Trim();
            _settings.ReverbUrl = reverbUrlTextBox.Text.Trim();
            _settings.ReverbKey = reverbKeyTextBox.Text.Trim();
            _settings.Save();

            DialogResult = DialogResult.OK;
            System.Threading.Thread.Sleep(1000); // Show success message for 1 second
            this.Close();
        }

        /// <summary>
        /// Validate URL format
        /// </summary>
        private bool IsValidUrl(string url)
        {
            try
            {
                // Check if URL starts with http, https, ws, or wss
                if (!url.StartsWith("http://") && !url.StartsWith("https://") &&
                    !url.StartsWith("ws://") && !url.StartsWith("wss://"))
                {
                    return false;
                }

                // Try to create URI - this will validate format
                var uri = new Uri(url);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Test both Reverb and HTTP connections
        /// </summary>
        private async Task<bool> TestConnections()
        {
            try
            {
                // Test Reverb connection first
                bool reverbConnected = await TestReverbConnection();
                if (!reverbConnected)
                {
                    statusLabel.Text = "? Cannot connect to Reverb server. Please verify Reverb URL and Key.";
                    return false;
                }

                // Test HTTP connection
                bool httpConnected = await TestHttpConnection();
                if (!httpConnected)
                {
                    statusLabel.Text = "? Cannot connect to HTTP server. Please verify Server URL.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                statusLabel.Text = $"? Connection test error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Test Reverb WebSocket connection
        /// </summary>
        private async Task<bool> TestReverbConnection()
        {
            try
            {
                using (var testSocket = new ClientWebSocket())
                {
                    var uri = new Uri($"{reverbUrlTextBox.Text.Trim()}/app/{reverbKeyTextBox.Text.Trim()}?protocol=7&client=test");
                    var timeout = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(5));

                    await testSocket.ConnectAsync(uri, timeout.Token);

                    if (testSocket.State == WebSocketState.Open)
                    {
                        await testSocket.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Test complete",
                            System.Threading.CancellationToken.None);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Reverb connection test failed: {ex.Message}");
            }

            return false;
        }

        /// <summary>
        /// Test HTTP connection
        /// </summary>
        private async Task<bool> TestHttpConnection()
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var url = $"{serverUrlTextBox.Text.Trim()}/api/health";
                    var response = await client.GetAsync(url);
                    return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"HTTP connection test failed: {ex.Message}");
            }

            return false;
        }
    }
}
