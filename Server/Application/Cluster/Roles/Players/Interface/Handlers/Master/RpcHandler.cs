using System.Collections;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Processes;
using Utilities.Operation;
using IClient = Cluster.Protocols.Master.Players.IClient;

namespace Cluster.Roles.Players.Interface.Master
{
    class RpcHandler
        : BaseRpcHandler<IClient>,
          IClient.IReceiver
    {
        readonly PlayersMasterConnector _playersMasterConnector;

        public RpcHandler(Services.DI.IContainer diContainer, PlayersMasterConnector playersMasterConnector)
            : base(diContainer.Resolve<ParallelProcessor>())
        {
            _playersMasterConnector = playersMasterConnector;
        }

        IEnumerator IClient.IReceiver.Start(Host playersMasterHost)
        {
            yield return ConnectToPlayersMaster(playersMasterHost);
        }

        IEnumerator ConnectToPlayersMaster(Host playersMasterHost)
        {
            var playersMasterServerAddress = new AsyncResult<ServerAddress>();

            yield return playersMasterHost.ResolveHost(playersMasterServerAddress);

            _playersMasterConnector.Connect(playersMasterServerAddress.Get());
        }
    }
}
