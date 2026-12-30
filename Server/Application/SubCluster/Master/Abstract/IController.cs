using Network.Common;
using Network.Common.DataTypes;

namespace SubCluster.Master
{
    public interface IController
    {
        void AddWorker(string workerId, int balancerScore, IRpcSender rpcSender, Host incomingConnectionsHost);
        void RemoveWorker(string workerId);
        void SetWorkerBalancerScore(string workerId, int balancerScore);
        string AddConsumer(long consumerId, string workerId);
        void RemoveConsumer(string sessionToken);
        void EnableWorker(string workerId);
        void DisableWorker(string workerId);
    }
}
