using Monitoring.Log;
using Services.Processes;
using Services.Timer;

namespace SubCluster.Worker
{
    public abstract class Worker<TConsumer, TInitContext, TDeinitContext, TConsumerData>
        where TConsumer : BaseConsumer<TInitContext, TDeinitContext>
        where TConsumerData : IConsumerData
    {
        public IModel<TConsumer, TConsumerData> model => _model;
        public IController<TInitContext, TDeinitContext, TConsumerData> controller => _controller;

        readonly IModel<TConsumer, TConsumerData> _model;
        readonly IController<TInitContext, TDeinitContext, TConsumerData> _controller;

        protected Worker(ITimer platformTimer, ILogger logger, ParallelProcessor parallelProcessor,
            IMasterNotifier masterNotifier, IConsumerFactory<TConsumer, TInitContext, TDeinitContext> consumerFactory)
        {
            var consumersRepository = new Data.ConsumersRepository<TConsumer>();
            var candidatesRepository = new Data.CandidatesRepository<TConsumerData>();

            var consumers = new Logic.Consumers<TConsumer, TInitContext, TDeinitContext, TConsumerData>(
                consumersRepository,
                candidatesRepository,
                consumerFactory,
                platformTimer,
                masterNotifier
            );

            var expiredCandidatesMonitor = new Logic.ExpiredCandidatesMonitor<TConsumerData>(
                candidatesRepository,
                platformTimer,
                parallelProcessor,
                masterNotifier,
                logger
            );

            var model = new Interface.Model<TConsumer, TConsumerData>(consumersRepository, candidatesRepository);

            var controller =
                new Interface.Controller<TConsumer, TInitContext, TDeinitContext, TConsumerData>(consumers);

            _model = model;
            _controller = controller;
        }
    }
}
