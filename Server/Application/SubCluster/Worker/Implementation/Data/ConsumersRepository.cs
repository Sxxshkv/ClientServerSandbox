using System.Collections.Generic;

namespace SubCluster.Worker.Data
{
    class ConsumersRepository<TConsumer>
        where TConsumer : BaseConsumer
    {
        public IReadOnlyDictionary<string, TConsumer> bySessionToken => _bySessionToken;

        readonly Dictionary<string, TConsumer> _bySessionToken;

        public ConsumersRepository()
        {
            _bySessionToken = new Dictionary<string, TConsumer>();
        }

        public void Add(string sessionToken, TConsumer consumer)
        {
            _bySessionToken.Add(sessionToken, consumer);
        }

        public void Remove(string sessionToken)
        {
            _bySessionToken.Remove(sessionToken);
        }
    }
}
