using System;

namespace WinFormsApp1.Model
{
    public class BrowserActivity
    {
        public string IpAddress { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
        public string Browser { get; set; }
        public TimeSpan Duration { get; set; }
        public string RfidUid { get; set; }
    }
}
