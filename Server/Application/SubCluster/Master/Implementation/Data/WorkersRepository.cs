using System.Collections.Generic;
using System.Linq;
using Network.Common.DataTypes;

namespace SubCluster.Master.Data
{
    class WorkersRepository
    {
        public IReadOnlyList<Worker> enabledWorkers => _enabledWorkers;
        public IReadOnlyList<Worker> disabledWorkers => _disabledWorkers;

        readonly List<Worker> _enabledWorkers;
        readonly List<Worker> _disabledWorkers;

        public WorkersRepository()
        {
            _enabledWorkers = new List<Worker>();
            _disabledWorkers = new List<Worker>();
        }

        public Worker GetWorker(string workerId)
        {
            return _enabledWorkers.FirstOrDefault(w => w.id == workerId)
             ?? _disabledWorkers.First(w => w.id == workerId);
        }

        public bool HasWorker(string workerId)
        {
            return _enabledWorkers.Any(w => w.id == workerId) || _disabledWorkers.Any(w => w.id == workerId);
        }

        public Worker GetWorker(Host host)
        {
            return _enabledWorkers.FirstOrDefault(w => w.incomingConnectionsHost == host)
             ?? _disabledWorkers.First(w => w.incomingConnectionsHost == host);
        }

        public void AddEnabled(Worker worker)
        {
            _enabledWorkers.Add(worker);
        }

        public void SetDisabled(string workerId)
        {
            Worker worker = _enabledWorkers.First(w => w.id == workerId);

            _enabledWorkers.Remove(worker);
            _disabledWorkers.Add(worker);
        }

        public void SetEnabled(string workerId)
        {
            Worker worker = _disabledWorkers.First(w => w.id == workerId);

            _disabledWorkers.Remove(worker);
            _enabledWorkers.Add(worker);
        }

        public void Remove(string workerId)
        {
            Worker worker = GetWorker(workerId);

            if (_enabledWorkers.Remove(worker))
            {
                return;
            }

            _disabledWorkers.Remove(worker);
        }
    }
}
