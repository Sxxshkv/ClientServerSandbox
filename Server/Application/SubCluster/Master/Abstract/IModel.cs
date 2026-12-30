using Network.Common.DataTypes;

namespace SubCluster.Master
{
    public interface IModel
    {
        WorkerInfo GetWorkerInfo(string workerId);
        bool HasWorker(string workerId);
        bool IsWorkerEnabled(string workerId);
        string GetWorkerIdByHost(Host host);
        ConsumerInfo FindConsumer(string sessionToken);
        ConsumerInfo FindConsumer(long consumerId);
        string GetBestWorker();
    }
}
