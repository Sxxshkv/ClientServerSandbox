using System;
using Network.Common.DataTypes;

namespace Client
{
    public static class Config
    {
        public class Network
        {
            public int netVersion;
            public Host playerAuthorizationServerHost;
            public TimeSpan connectingTimeout;
            public TimeSpan requestTimeout;
            public TimeSpan rpcResultTimeout;
            public TimeSpan disconnectTimeout;
            public TimeSpan disconnectDelay;
            public int compressorCapacity;
        }

        static Host localHost = new Host
        {
            name = "localhost",
            port = 5000
        };

        public static int clockRate = 60;
        public static TimeSpan playerContextAwaitingTimeout = TimeSpan.FromSeconds(15);

        public static Network network = new Network
        {
            netVersion = 1,
            playerAuthorizationServerHost = localHost,
            connectingTimeout = TimeSpan.FromSeconds(5),
            requestTimeout = TimeSpan.FromSeconds(10),
            rpcResultTimeout = TimeSpan
               .FromMinutes(3)
               .Add(TimeSpan.FromSeconds(30)),
            disconnectTimeout = TimeSpan.FromMinutes(3),
            disconnectDelay = TimeSpan.FromSeconds(15),
            compressorCapacity = 512 * 1024
        };
    }
}
