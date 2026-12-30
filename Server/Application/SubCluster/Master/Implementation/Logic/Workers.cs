using Network.Common;
using Network.Common.DataTypes;

namespace SubCluster.Master.Logic
{
    class Workers
    {
        readonly Data.WorkersRepository _workersRepository;
        readonly Consumers _consumers;
        readonly Balancer.ISelector _balancerSelector;

        public Workers(Data.WorkersRepository workersRepository, Consumers consumers,
            Balancer.ISelector balancerSelector)
        {
            _workersRepository = workersRepository;
            _consumers = consumers;
            _balancerSelector = balancerSelector;
        }

        public void AddWorker(string workerId, int balancerScore, IRpcSender rpcSender, Host incomingConnectionsHost)
        {
            var worker = new Data.Worker(workerId, balancerScore, rpcSender, incomingConnectionsHost);
            _workersRepository.AddEnabled(worker);
        }

        public void RemoveWorker(string workerId)
        {
            _workersRepository.Remove(workerId);
            _consumers.RemoveAllForWorker(workerId);
        }

        public void EnableWorker(string workerId)
        {
            _workersRepository.SetEnabled(workerId);
        }

        public void DisableWorker(string workerId)
        {
            _workersRepository.SetDisabled(workerId);
        }

        public void SetWorkerBalancerScore(string workerId, int balancerScore)
        {
            Data.Worker worker = _workersRepository.GetWorker(workerId);
            worker.SetBalancerScore(balancerScore);
        }

        public string GetBest()
        {
            Data.Worker bestWorker = _balancerSelector.GetBestScoreProvider(_workersRepository.enabledWorkers);

            return bestWorker.id;
        }
    }
}
