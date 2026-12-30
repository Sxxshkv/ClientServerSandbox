using Cluster.Protocols.PlayersMaster.Players;
using Network.Common;
using Services.Processes;

namespace Cluster.Roles.PlayersMaster.Interface.Players
{
    class RpcHandler
        : BaseRpcHandler<IServer>,
          IServer.IReceiver
    {
        readonly IProcessHandler _getPlayerBalanceInfoProcess;
        readonly SubCluster.Master.Master _subClusterMaster;

        public RpcHandler(Services.DI.IContainer diContainer, SubCluster.Master.Master subClusterMaster)
            : base(diContainer.Resolve<ParallelProcessor>())
        {
            _subClusterMaster = subClusterMaster;
        }

        void IServer.IReceiver.ConsumersRemoved(string[] sessionTokens)
        {
            foreach (string sessionToken in sessionTokens)
            {
                _subClusterMaster.controller.RemoveConsumer(sessionToken);
            }
        }

        void IServer.IReceiver.ConsumerRemoved(string sessionToken)
        {
            _subClusterMaster.controller.RemoveConsumer(sessionToken);
        }

        public void OnDisconnected()
        {
            _getPlayerBalanceInfoProcess.Interrupt();
        }
    }
}
