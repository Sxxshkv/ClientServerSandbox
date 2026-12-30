using System;
using System.Net;
using System.Net.Sockets;

namespace Utilities.Network
{
    public static class SelfIpProvider
    {
        public static string GetSelfIpAddress()
        {
            string hostName = Dns.GetHostName();
            IPAddress[] hostAddresses = Dns.GetHostAddresses(hostName);
            IPAddress ip = Array.Find(hostAddresses, a => a.AddressFamily == AddressFamily.InterNetwork);

            if (ip == null)
            {
                ip = Array.Find(hostAddresses, a => a.AddressFamily == AddressFamily.InterNetworkV6);
            }

            if (ip != null)
            {
                return ip.ToString();
            }

            return Dns.GetHostEntry("localhost")
               .HostName;
        }
    }
}
