namespace SubCluster.Worker.Interface
{
    class Controller<TConsumer, TInitContext, TDeinitContext, TConsumerData>
        : IController<TInitContext, TDeinitContext, TConsumerData>
        where TConsumer : BaseConsumer<TInitContext, TDeinitContext>
        where TConsumerData : IConsumerData
    {
        readonly Logic.Consumers<TConsumer, TInitContext, TDeinitContext, TConsumerData> _consumers;

        public Controller(Logic.Consumers<TConsumer, TInitContext, TDeinitContext, TConsumerData> consumers)
        {
            _consumers = consumers;
        }

        public void AddCandidate(TConsumerData consumerData)
        {
            _consumers.AddCandidate(consumerData);
        }

        public void CreateConsumer(string sessionToken, TInitContext initContext)
        {
            _consumers.CreateConsumer(sessionToken, initContext);
        }

        public void StartConsumerInit(string sessionToken, TInitContext initContext)
        {
            _consumers.StartConsumerInit(sessionToken, initContext);
        }

        public void StartConsumerDeinit(string sessionToken, TDeinitContext deinitContext)
        {
            _consumers.StartConsumerDeinit(sessionToken, deinitContext);
        }
    }
}
