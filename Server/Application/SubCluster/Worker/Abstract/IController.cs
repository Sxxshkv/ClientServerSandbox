namespace SubCluster.Worker
{
    public interface IController<in TInitContext, in TDeinitContext, in TConsumerData>
        where TConsumerData : IConsumerData
    {
        void AddCandidate(TConsumerData consumerData);
        void CreateConsumer(string sessionToken, TInitContext initContext);
        void StartConsumerInit(string sessionToken, TInitContext initContext);
        void StartConsumerDeinit(string sessionToken, TDeinitContext deinitContext);
    }
}
