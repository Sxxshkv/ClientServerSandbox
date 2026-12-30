using Cluster.Roles.Players.Data;
using SubCluster.Worker;
using Utilities.Operation;

namespace Cluster.Roles.Players.Logic.SubCluster
{
    class MasterNotifier : IMasterNotifier
    {
        readonly ConnectionsRepository _connectionsRepository;

        public MasterNotifier(ConnectionsRepository connectionsRepository)
        {
            _connectionsRepository = connectionsRepository;
        }

        public IOperation ConsumersRemoved(string[] sessionTokens)
        {
            return _connectionsRepository.playersMasterSender.ConsumersRemoved(sessionTokens);
        }

        public void ConsumerRemoved(string sessionToken)
        {
            // Check for playersMasterConnected covers the case when server been stopped
            // and all disconnects are called simultaneously.
            if (_connectionsRepository.playersMasterConnected)
            {
                _connectionsRepository.playersMasterSender.ConsumerRemoved(sessionToken);
            }
        }
    }
}
