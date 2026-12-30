using Network.Common;
using Network.Common.DataTypes;

namespace SubCluster.Master.Interface
{
    class Controller : IController
    {
        readonly Logic.Workers _workers;
        readonly Logic.Consumers _consumers;

        public Controller(Logic.Workers workers, Logic.Consumers consumers)
        {
            _workers = workers;
            _consumers = consumers;
        }

        public void AddWorker(string workerId, int balancerScore, IRpcSender rpcSender, Host incomingConnectionsHost)
        {
            _workers.AddWorker(workerId, balancerScore, rpcSender, incomingConnectionsHost);
        }

        public void RemoveWorker(string workerId)
        {
            _workers.RemoveWorker(workerId);
        }

        public void SetWorkerBalancerScore(string workerId, int balancerScore)
        {
            _workers.SetWorkerBalancerScore(workerId, balancerScore);
        }

        public void EnableWorker(string workerId)
        {
            _workers.EnableWorker(workerId);
        }

        public void DisableWorker(string workerId)
        {
            _workers.DisableWorker(workerId);
        }

        public string AddConsumer(long consumerId, string workerId)
        {
            return _consumers.AddConsumer(consumerId, workerId);
        }

        public void RemoveConsumer(string sessionToken)
        {
            _consumers.RemoveConsumer(sessionToken);
        }
    }
}
