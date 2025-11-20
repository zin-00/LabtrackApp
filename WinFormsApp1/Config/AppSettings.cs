using System;
using System.IO;
using Newtonsoft.Json;

namespace WinFormsApp1.Config
{
    public class AppSettings
    {
        public string ServerUrl { get; set; }
        public string ReverbUrl { get; set; }
        public string ReverbKey { get; set; }

        private static readonly string ConfigFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LabTrack",
            "config.json"
        );

        private static readonly string ConfigDirectory = Path.GetDirectoryName(ConfigFilePath);

        /// <summary>
        /// Load configuration from file or create with defaults
        /// </summary>
        public static AppSettings LoadOrCreate()
        {
            try
            {
                // Create directory if it doesn't exist
                if (!Directory.Exists(ConfigDirectory))
                {
                    Directory.CreateDirectory(ConfigDirectory);
                }

                // If config file exists, load it
                if (File.Exists(ConfigFilePath))
                {
                    var json = File.ReadAllText(ConfigFilePath);
                    return JsonConvert.DeserializeObject<AppSettings>(json) ?? GetDefaults();
                }

                // Create default config
                var settings = GetDefaults();
                settings.Save();
                return settings;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading config: {ex.Message}");
                return GetDefaults();
            }
        }

        /// <summary>
        /// Get default settings
        /// </summary>
        private static AppSettings GetDefaults()
        {
            return new AppSettings
            {
                ServerUrl = "http://192.168.1.25:8000",
                ReverbUrl = "ws://192.168.1.25:8080",
                ReverbKey = "zfw9iorec1mrb9z6pzeg"
            };
        }

        /// <summary>
        /// Save configuration to file
        /// </summary>
        public void Save()
        {
            try
            {
                if (!Directory.Exists(ConfigDirectory))
                {
                    Directory.CreateDirectory(ConfigDirectory);
                }

                var json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(ConfigFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving config: {ex.Message}");
            }
        }

        /// <summary>
        /// Get config file path for debugging
        /// </summary>
        public static string GetConfigPath()
        {
            return ConfigFilePath;
        }
    }
}
