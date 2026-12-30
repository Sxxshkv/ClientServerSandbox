using Cluster.Protocols.Master.PlayersMaster;
using Network.Common;
using Network.Common.DataTypes;
using Services.Network;

namespace Cluster.Roles.PlayersMaster
{
    public class Role : IRole
    {
        readonly Data.ConnectionsRepository _clusterConnectionsRepository;
        readonly INetwork _network;
        readonly IConnectionHandler[] _connectionHandlers;

        public Role(Services.DI.IContainer diContainer, Host masterServerHost, Host selfHost)
        {
            INetwork network = diContainer.Resolve<INetwork>();

            var clusterConnectionsRepository = new Data.ConnectionsRepository();
            var playerLocks = new Data.PlayerLocks();

            var masterRpcHandler = new Interface.Master.RpcHandler(diContainer, clusterConnectionsRepository);

            var masterConnector = new Interface.MasterConnector(
                diContainer,
                masterServerHost,
                clusterConnectionsRepository,
                masterRpcHandler
            );

            var subClusterBalancerSelector = new Logic.BalancerSelector();
            var subClusterMaster = new SubCluster.Master.Master(subClusterBalancerSelector);

            var playerAllocator = new Logic.PlayerAllocator(subClusterMaster, playerLocks);

            var connectionHandlers = new IConnectionHandler[]
            {
                new Interface.Authorization.ConnectionHandler(diContainer, clusterConnectionsRepository, playerAllocator),
                new Interface.Players.ConnectionHandler(diContainer, clusterConnectionsRepository, subClusterMaster),
            };

            foreach (IConnectionHandler connectionHandler in connectionHandlers)
            {
                network.AddConnectionHandler(connectionHandler);
            }

            _network = network;
            _clusterConnectionsRepository = clusterConnectionsRepository;
            _connectionHandlers = connectionHandlers;

            masterConnector.Connect(selfHost);
        }

        public void Deinitialize()
        {
            foreach (IConnectionHandler connectionHandler in _connectionHandlers)
            {
                _network.RemoveConnectionHandler(connectionHandler);
                connectionHandler.Deinitialize();
            }

            _clusterConnectionsRepository.masterConnection?.Disconnect(IConnection.DisconnectCodes.RoleStopped);
        }
    }
}
