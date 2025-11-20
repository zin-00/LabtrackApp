using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace WinFormsApp1.Helper
{
    public static class NetworkHelper
    {
        public static string GetIpAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "IP Address not found";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public static string GetMacAddress()
        {
            try
            {
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus == OperationalStatus.Up &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    {
                        return BitConverter.ToString(nic.GetPhysicalAddress().GetAddressBytes());
                    }
                }
                return "MAC Address not found";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
    }
}