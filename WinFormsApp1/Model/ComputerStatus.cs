using Newtonsoft.Json;

namespace WinFormsApp1.Model
{
    public class ComputerStatus
    {
        [JsonProperty("ip_address")]
        public string IpAddress { get; set; }

        [JsonProperty("mac_address")]
        public string MacAddress { get; set; }

        [JsonProperty("computer_number")]
        public string ComputerNumber { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("is_online")]
        public bool IsOnline { get; set; }

        [JsonProperty("is_lock")]
        public bool IsLocked { get; set; }

        [JsonProperty("pc_number")]
        public string PcNumber { get; set; }

        [JsonProperty("name")]
        public string LabName { get; set; }
    }
}