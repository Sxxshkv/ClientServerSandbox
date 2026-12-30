using Cluster.Protocols.PlayersMaster.Players;
using Network.Common;
using Player;
using Services.Processes;

namespace Cluster.Roles.Players.Interface.PlayersMaster
{
    class RpcHandler
        : BaseRpcHandler<IClient>,
          IClient.IReceiver
    {
        readonly Logic.SubCluster.Players _subClusterPlayers;

        public RpcHandler(Services.DI.IContainer diContainer, Logic.SubCluster.Players subClusterPlayers)
            : base(diContainer.Resolve<ParallelProcessor>())
        {
            _subClusterPlayers = subClusterPlayers;
        }

        void IClient.IReceiver.AllocatePlayer(long playerId, string sessionToken)
        {
            _subClusterPlayers.controller.AddCandidate(new ConsumerData(playerId, sessionToken));
        }
    }
}
