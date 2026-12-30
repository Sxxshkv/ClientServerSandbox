using System.Collections.Generic;

namespace SubCluster.Worker
{
    public interface IModel<TConsumer, TConsumerData>
        where TConsumer : BaseConsumer
        where TConsumerData : IConsumerData
    {
        IReadOnlyDictionary<string, TConsumer> consumers { get; }

        bool HasCandidate(string sessionToken);
        TConsumerData GetCandidateConsumerData(string sessionToken);
    }
}
