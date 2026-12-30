using System;
using System.Collections.Generic;
using Network.Common;
using Services.Network.LiteNetLibAdapter;

namespace Services.Network.Client
{
    public class RequestConfiguration
    {
        public ServerAddress serverAddress;
        public TimeSpan connectTimeout;
        public TimeSpan executeTimeout;
    }

    public class ConnectionConfiguration
    {
        public ServerAddress serverAddress;
        public TimeSpan timeout;
        public IReadOnlyCollection<IRpcHandler> initialRpcHandlers;
    }
}
