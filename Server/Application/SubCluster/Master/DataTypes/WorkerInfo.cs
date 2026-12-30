using Network.Common;
using Network.Common.DataTypes;

namespace SubCluster.Master
{
    public struct WorkerInfo
    {
        public IRpcSender rpcSender;
        public Host incomingConnectionsHost;
    }
}
