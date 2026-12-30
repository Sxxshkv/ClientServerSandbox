namespace SubCluster.Worker
{
    public interface IConsumerData
    {
        long consumerId { get; }
        string sessionToken { get; }
    }
}
