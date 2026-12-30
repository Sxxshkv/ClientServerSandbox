using Cluster.Protocols.PlayersMaster.Authorization;
using Network.Common;

namespace Cluster.Roles.Authorization.Data
{
    class ConnectionsRepository
    {
        public IRpcConnection masterConnection => _masterConnection;
        public IRpcConnection playersMasterConnection => _playersMasterConnection;
        public IServer.ISender playersMasterSender => _playersMasterSender;
        public bool allowedClientsConnections => _playersMasterConnection != null;

        IRpcConnection _masterConnection;
        IRpcConnection _playersMasterConnection;
        IServer.ISender _playersMasterSender;

        public void SetMasterConnection(IRpcConnection masterConnection)
        {
            _masterConnection = masterConnection;
        }

        public void SetPlayersMasterConnection(IRpcConnection connection)
        {
            _playersMasterConnection = connection;
            _playersMasterSender = connection.GetSender<IServer.ISender>();
        }
    }
}
