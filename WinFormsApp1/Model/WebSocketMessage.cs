using Newtonsoft.Json.Linq;

namespace WinFormsApp1.Model
{
    public class WebSocketMessage
    {
        public string Event { get; set; }
        public JToken Data { get; set; }
        public string Channel { get; set; }
    }
}