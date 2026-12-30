using Cluster.Protocols.Master.PlayersMaster;
using Network.Common;
using Services.Processes;

namespace Cluster.Roles.PlayersMaster.Interface.Master
{
    class RpcHandler
        : BaseRpcHandler<IClient>,
          IClient.IReceiver
    {
        readonly Data.ConnectionsRepository _clusterConnectionsRepository;

        public RpcHandler(Services.DI.IContainer diContainer, Data.ConnectionsRepository clusterConnectionsRepository)
            : base(diContainer.Resolve<ParallelProcessor>())
        {
            _clusterConnectionsRepository = clusterConnectionsRepository;
        }

        void IClient.IReceiver.Start()
        {
            _clusterConnectionsRepository.AllowIncomingConnections();
        }
    }
}
