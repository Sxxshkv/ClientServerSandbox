using System;
using Network.Common.DataTypes;

namespace Server
{
    public static class Config
    {
        public class Network
        {
            public int netVersion;
            public ushort port;
            public string publicSelfHostName;
            public Host masterServerHost;
            public TimeSpan connectingTimeout;
            public TimeSpan rpcResultTimeout;
            public TimeSpan disconnectTimeout;
            public int maxConcurrentConnections;
        }

        public static int clockRate = 20;

        static Host localHost = new Host
        {
            name = "localhost",
            port = 5000
        };

        //TODO: read from json to configsRep

        public static readonly Network network = new Network
        {
            netVersion = 1,
            port = localHost.port,
            publicSelfHostName = localHost.name,
            masterServerHost = localHost,
            connectingTimeout = TimeSpan.FromSeconds(5),
            rpcResultTimeout = TimeSpan
               .FromMinutes(3)
               .Add(TimeSpan.FromSeconds(30)),
            disconnectTimeout = TimeSpan.FromMinutes(3),
            maxConcurrentConnections = 512
        };
    }
}
