using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using Services.Network.LiteNetLibAdapter;
using Utilities.Operation;

namespace Network.Common.DataTypes
{
    public class Host
    {
        public string name;
        public ushort port;

        public override string ToString()
        {
            return $"{name}:{port}";
        }

        public override bool Equals(object obj)
        {
            return this == obj as Host;
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ port;
        }

        public static bool operator ==(Host lhs, Host rhs)
        {
            if (lhs is null
             && rhs is null)
            {
                return true;
            }

            if ((!(lhs is null) && rhs is null)
             || lhs is null)
            {
                return false;
            }

            return lhs.name == rhs.name && lhs.port == rhs.port;
        }

        public static bool operator !=(Host lhs, Host rhs)
        {
            return !(lhs == rhs);
        }
    }

    public class ResolveHostException : Exception
    {
        public ResolveHostException(Exception innerException)
            : base("Can't resolve host", innerException) { }
    }

    public static class HostExtensions
    {
        public static IEnumerator ResolveHost(this Host host, AsyncResult<ServerAddress> asyncResult)
        {
            IAsyncResult dnsAsyncResult = Dns.BeginGetHostAddresses(host.name, requestCallback: null, state: null);

            while (!dnsAsyncResult.IsCompleted)
            {
                yield return null;
            }

            IPAddress ip;

            try
            {
                IPAddress[] addressList = Dns.EndGetHostAddresses(dnsAsyncResult);

                ip = Array.Find(addressList, a => a.AddressFamily == AddressFamily.InterNetwork)
                 ?? Array.Find(addressList, a => a.AddressFamily == AddressFamily.InterNetworkV6);
            }
            catch (Exception exception)
            {
                throw new ResolveHostException(exception);
            }

            if (ip == null)
            {
                throw new Exception("Failed to resolve host name")
                {
                    Data =
                    {
                        { "HostName", host.name }
                    }
                };
            }

            asyncResult.Set(
                new ServerAddress
                {
                    ip = ip.ToString(),
                    port = host.port
                }
            );
        }

        public static Host Parse(string hostString)
        {
            string[] arr = hostString.Split(':');

            return new Host
            {
                name = arr[0],
                port = ushort.Parse(arr[1])
            };
        }

        public static Host NewHttps(string address)
        {
            const string httpsPrefix = "https://";

            if (!address.StartsWith(httpsPrefix))
            {
                address = httpsPrefix + address;
            }

            return new Host
            {
                name = address,
                port = 443
            };
        }

        public static Host NewHttp(string address)
        {
            const string httpPrefix = "http://";

            if (!address.StartsWith(httpPrefix))
            {
                address = httpPrefix + address;
            }

            return new Host
            {
                name = address,
                port = 80
            };
        }
    }
}
