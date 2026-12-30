using Utilities.Operation;

namespace SubCluster.Worker
{
    public interface IMasterNotifier
    {
        IOperation ConsumersRemoved(string[] sessionTokens);
        void ConsumerRemoved(string sessionToken);
    }
}
