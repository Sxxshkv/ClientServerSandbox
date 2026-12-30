using System.Collections.Generic;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network;
using Services.Processes;
using Services.Timer;

namespace Cluster.Roles.Players
{
    public class Role : IRole
    {
        readonly Interface.Master.RpcHandler _masterRpcHandler;
        readonly INetwork _network;
        readonly Data.ConnectionsRepository _clusterConnectionsRepository;
        readonly Interface.Client.ConnectionHandler _clientConnectionHandler;

        public Role(Services.DI.IContainer diContainer, Host masterServerHost, Host publicSelfHost)
        {
            var network = diContainer.Resolve<INetwork>();
            var parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            var platformTimer = diContainer.Resolve<ITimer>();
            var logger = diContainer.Resolve<ILogger>();

            var connectionsRepository = new Data.ConnectionsRepository();

            var subClusterMasterNotifier = new Logic.SubCluster.MasterNotifier(connectionsRepository);
            var playerFactory = new Logic.SubCluster.PlayerFactory(diContainer);

            var subClusterPlayers = new Logic.SubCluster.Players(
                platformTimer,
                logger,
                parallelProcessor,
                subClusterMasterNotifier,
                playerFactory
            );

            string workerId = Guid.Guid.Generate();

            var playerMasterRpcHandlers = new List<IRpcHandler>
            {
                new Interface.PlayersMaster.RpcHandler(diContainer, subClusterPlayers)
            };

            var playersMasterConnector = new Interface.PlayersMasterConnector(
                diContainer,
                connectionsRepository,
                workerId,
                publicSelfHost,
                playerMasterRpcHandlers
            );

            var masterRpcHandler = new Interface.Master.RpcHandler(diContainer, playersMasterConnector);

            var masterConnector = new Interface.MasterConnector(
                diContainer,
                masterServerHost,
                connectionsRepository,
                new[]
                {
                    masterRpcHandler
                }
            );

            var clientConnectionHandler = new Interface.Client.ConnectionHandler(
                diContainer,
                subClusterPlayers,
                connectionsRepository
            );

            network.AddConnectionHandler(clientConnectionHandler);

            _network = network;
            _clusterConnectionsRepository = connectionsRepository;
            _clientConnectionHandler = clientConnectionHandler;

            masterConnector.Connect();
        }

        public void Deinitialize()
        {
            _network.RemoveConnectionHandler(_clientConnectionHandler);
            _clientConnectionHandler.Deinitialize();

            _clusterConnectionsRepository.playersMasterConnection?.Disconnect(
                Protocols.PlayersMaster.Players.IConnection.DisconnectCodes.RoleStopped
            );

            _clusterConnectionsRepository.masterConnection?.Disconnect(
                Protocols.Master.Players.IConnection.DisconnectCodes.RoleStopped
            );
        }
    }
}
