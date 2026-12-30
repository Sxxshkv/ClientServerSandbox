using Network.Common;

namespace Cluster.Roles.PlayersMaster.Data
{
    class ConnectionsRepository
    {
        public IRpcConnection masterConnection => _masterConnection;
        public bool incomingConnectionsAllowed => _incomingConnectionsAllowed;

        IRpcConnection _masterConnection;
        bool _incomingConnectionsAllowed;

        public void SetMasterConnection(IRpcConnection masterConnection)
        {
            _masterConnection = masterConnection;
        }

        public void AllowIncomingConnections()
        {
            _incomingConnectionsAllowed = true;
        }
    }
}
