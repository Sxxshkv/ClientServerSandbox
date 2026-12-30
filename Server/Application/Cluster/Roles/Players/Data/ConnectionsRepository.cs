using Network.Common;
using Network.Common.DataTypes;

namespace Cluster.Roles.Players.Data
{
    class ConnectionsRepository
    {
        public IRpcConnection masterConnection => _masterConnection;
        public IRpcConnection playersMasterConnection => _playersMasterConnection;
        public Protocols.PlayersMaster.Players.IServer.ISender playersMasterSender => _playersMasterSender;
        public bool allowedClientsConnections => _playersMasterConnection != null;

        public bool playersMasterConnected =>
            _playersMasterConnection.stateMachine.state != RpcConnectionState.Disconnected;

        IRpcConnection _masterConnection;
        IRpcConnection _playersMasterConnection;
        Protocols.PlayersMaster.Players.IServer.ISender _playersMasterSender;

        public void SetMasterConnection(IRpcConnection masterConnection)
        {
            _masterConnection = masterConnection;
        }

        public void SetPlayersMasterConnection(IRpcConnection connection)
        {
            _playersMasterConnection = connection;

            _playersMasterSender = connection.GetSender<Protocols.PlayersMaster.Players.IServer.ISender>();
        }
    }
}
