using System;
using Cluster.Protocols.PlayersMaster.Players;
using Services.Timer;

namespace SubCluster.Worker.Logic
{
    class Consumers<TConsumer, TInitContext, TDeinitContext, TConsumerData>
        where TConsumer : BaseConsumer<TInitContext, TDeinitContext>
        where TConsumerData : IConsumerData
    {
        static readonly TimeSpan CandidateLifetime = TimeSpan.FromMinutes(5);

        readonly Data.ConsumersRepository<TConsumer> _consumersRepository;
        readonly Data.CandidatesRepository<TConsumerData> _candidatesRepository;
        readonly ITimer _timer;
        readonly IConsumerFactory<TConsumer, TInitContext, TDeinitContext> _consumerFactory;
        readonly IMasterNotifier _masterNotifier;

        public Consumers(Data.ConsumersRepository<TConsumer> consumersRepository,
            Data.CandidatesRepository<TConsumerData> candidatesRepository,
            IConsumerFactory<TConsumer, TInitContext, TDeinitContext> consumerFactory, ITimer timer,
            IMasterNotifier masterNotifier)
        {
            _consumersRepository = consumersRepository;
            _candidatesRepository = candidatesRepository;
            _timer = timer;
            _consumerFactory = consumerFactory;
            _masterNotifier = masterNotifier;
        }

        public void AddCandidate(TConsumerData consumerData)
        {
            TimeSpan expirationTimestamp = _timer.timestamp + CandidateLifetime;
            _candidatesRepository.Add(consumerData, expirationTimestamp);
        }

        public void CreateConsumer(string sessionToken, TInitContext initContext)
        {
            if (!_candidatesRepository.bySessionToken.TryGetValue(
                sessionToken,
                out Data.Candidate<TConsumerData> candidate
            ))
            {
                throw new CandidateNotFoundException();
            }

            TConsumer consumer = _consumerFactory.Create(
                initContext,
                candidate.consumerData.consumerId,
                DateTime.UtcNow,
                sessionToken
            );

            _consumersRepository.Add(sessionToken, consumer);
            _candidatesRepository.Remove(sessionToken);
        }

        public void StartConsumerInit(string sessionToken, TInitContext initContext)
        {
            if (!_consumersRepository.bySessionToken.TryGetValue(sessionToken, out TConsumer consumer))
            {
                throw new ConsumerNotFoundException();
            }

            consumer.onStateChanged += () => OnConsumerStateChanged(sessionToken, consumer);

            consumer.StartInit(initContext);
        }

        public void StartConsumerDeinit(string sessionToken, TDeinitContext deinitContext)
        {
            if (!_consumersRepository.bySessionToken.TryGetValue(sessionToken, out TConsumer consumer))
            {
                throw new ConsumerNotFoundException();
            }

            consumer.StartDeinit(deinitContext);
        }

        void OnConsumerStateChanged(string sessionToken, TConsumer consumer)
        {
            switch (consumer.state)
            {
                case ConsumerState.Deinited:
                    {
                        _consumersRepository.Remove(sessionToken);
                        _masterNotifier.ConsumerRemoved(sessionToken);
                    }

                    break;
            }
        }
    }
}
