using System.Collections;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Processes;
using Utilities.Operation;

namespace Cluster.Roles.Authorization.Interface.Master
{
    class RpcHandler
        : BaseRpcHandler<Protocols.Master.Authorization.IClient>,
          Protocols.Master.Authorization.IClient.IReceiver
    {
        readonly PlayersMasterConnector _playersMasterConnector;

        public RpcHandler(Services.DI.IContainer diContainer, PlayersMasterConnector playersMasterConnector)
            : base(diContainer.Resolve<ParallelProcessor>())
        {
            _playersMasterConnector = playersMasterConnector;
        }

        IEnumerator Protocols.Master.Authorization.IClient.IReceiver.Start(Host playersMasterHost)
        {
            var playersMasterServerAddress = new AsyncResult<ServerAddress>();

            yield return playersMasterHost.ResolveHost(playersMasterServerAddress);

            _playersMasterConnector.Connect(playersMasterServerAddress.Get());
        }
    }
}
