using SubCluster.Worker;

namespace Player
{
    public class ConsumerData : IConsumerData
    {
        public long consumerId => _consumerId;
        public string sessionToken => _sessionToken;

        readonly long _consumerId;
        readonly string _sessionToken;

        public ConsumerData(long consumerId, string sessionToken)
        {
            _consumerId = consumerId;
            _sessionToken = sessionToken;
        }
    }
}
