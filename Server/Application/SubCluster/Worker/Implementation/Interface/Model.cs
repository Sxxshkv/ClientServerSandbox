using System.Collections.Generic;

namespace SubCluster.Worker.Interface
{
    class Model<TConsumer, TConsumerData> : IModel<TConsumer, TConsumerData>
        where TConsumer : BaseConsumer
        where TConsumerData : IConsumerData
    {
        public IReadOnlyDictionary<string, TConsumer> consumers => _consumersRepository.bySessionToken;

        readonly Data.ConsumersRepository<TConsumer> _consumersRepository;
        readonly Data.CandidatesRepository<TConsumerData> _candidatesRepository;

        public Model(Data.ConsumersRepository<TConsumer> consumersRepository,
            Data.CandidatesRepository<TConsumerData> candidatesRepository)
        {
            _consumersRepository = consumersRepository;
            _candidatesRepository = candidatesRepository;
        }

        public bool HasCandidate(string sessionToken)
        {
            return _candidatesRepository.bySessionToken.ContainsKey(sessionToken);
        }

        public TConsumerData GetCandidateConsumerData(string sessionToken)
        {
            if (!_candidatesRepository.bySessionToken.TryGetValue(
                sessionToken,
                out Data.Candidate<TConsumerData> candidate
            ))
            {
                throw new CandidateNotFoundException();
            }

            return candidate.consumerData;
        }
    }
}
