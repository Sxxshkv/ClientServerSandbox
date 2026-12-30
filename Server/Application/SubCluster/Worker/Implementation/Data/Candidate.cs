using System;

namespace SubCluster.Worker.Data
{
    class Candidate<TConsumerData>
        where TConsumerData : IConsumerData
    {
        public TConsumerData consumerData => _consumerData;
        public TimeSpan expirationTimestamp => _expirationTimestamp;

        readonly TConsumerData _consumerData;
        readonly TimeSpan _expirationTimestamp;

        public Candidate(TConsumerData consumerData, TimeSpan expirationTimestamp)
        {
            _consumerData = consumerData;
            _expirationTimestamp = expirationTimestamp;
        }
    }
}
