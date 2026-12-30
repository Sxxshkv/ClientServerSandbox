using Network.Common;
using Network.Common.DataTypes;

namespace SubCluster.Master.Data
{
    class Worker : Balancer.IScoreProvider
    {
        public string id => _id;
        public IRpcSender rpcSender => _rpcSender;
        public Host incomingConnectionsHost => _incomingConnectionsHost;
        int Balancer.IScoreProvider.score => _balancerScore;

        readonly string _id;
        readonly IRpcSender _rpcSender;
        readonly Host _incomingConnectionsHost;
        int _balancerScore;

        public Worker(string id, int balancerScore, IRpcSender rpcSender, Host incomingConnectionsHost)
        {
            _id = id;
            _balancerScore = balancerScore;
            _rpcSender = rpcSender;
            _incomingConnectionsHost = incomingConnectionsHost;
        }

        public void SetBalancerScore(int newBalancerScore)
        {
            _balancerScore = newBalancerScore;
        }
    }
}
