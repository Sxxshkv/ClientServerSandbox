using System;
using System.Linq;
using Network.Common.DataTypes;

namespace SubCluster.Master.Interface
{
    class Model : IModel
    {
        readonly Data.WorkersRepository _workersRepository;
        readonly Data.ConsumersRepository _consumersRepository;
        readonly Logic.Workers _workers;

        public Model(Data.WorkersRepository workersRepository, Data.ConsumersRepository consumersRepository,
            Logic.Workers workers)
        {
            _workersRepository = workersRepository;
            _consumersRepository = consumersRepository;
            _workers = workers;
        }

        public WorkerInfo GetWorkerInfo(string workerId)
        {
            Data.Worker worker = _workersRepository.GetWorker(workerId);

            return new WorkerInfo
            {
                rpcSender = worker.rpcSender,
                incomingConnectionsHost = worker.incomingConnectionsHost
            };
        }

        public bool HasWorker(string workerId)
        {
            return _workersRepository.HasWorker(workerId);
        }

        public bool IsWorkerEnabled(string workerId)
        {
            if (_workersRepository.disabledWorkers.Any(w => w.id == workerId))
            {
                return false;
            }

            if (_workersRepository.enabledWorkers.Any(w => w.id == workerId))
            {
                return true;
            }

            throw new Exception("Worker not found");
        }

        public string GetWorkerIdByHost(Host host)
        {
            Data.Worker worker = _workersRepository.GetWorker(host);

            return worker.id;
        }

        public ConsumerInfo FindConsumer(string sessionToken)
        {
            Data.Consumer consumer = _consumersRepository.Find(sessionToken);

            return consumer != null
                ? CreateConsumerInfo(consumer)
                : null;
        }

        public ConsumerInfo FindConsumer(long consumerId)
        {
            Data.Consumer consumer = _consumersRepository.Find(consumerId);

            return consumer != null
                ? CreateConsumerInfo(consumer)
                : null;
        }

        public string GetBestWorker()
        {
            return _workers.GetBest();
        }

        ConsumerInfo CreateConsumerInfo(Data.Consumer consumer)
        {
            return new ConsumerInfo
            {
                id = consumer.id,
                sessionToken = consumer.sessionToken,
                workerId = consumer.workerId
            };
        }
    }
}
