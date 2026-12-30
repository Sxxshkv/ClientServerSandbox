using System;
using System.Collections.Generic;
using Utilities.Extentions;

namespace SubCluster.Master.Data
{
    class ConsumersRepository
    {
        public int count => _bySessionTokens.Count;

        readonly Dictionary<string, Consumer> _bySessionTokens;
        readonly Dictionary<long, Consumer> _byIds;
        readonly Dictionary<string, List<Consumer>> _byWorkerId;

        public ConsumersRepository()
        {
            _bySessionTokens = new Dictionary<string, Consumer>();
            _byIds = new Dictionary<long, Consumer>();
            _byWorkerId = new Dictionary<string, List<Consumer>>();
        }

        public void Add(Consumer consumer)
        {
            _bySessionTokens.Add(consumer.sessionToken, consumer);
            _byIds.Add(consumer.id, consumer);

            if (!_byWorkerId.TryGetValue(consumer.workerId, out List<Consumer> list))
            {
                list = new List<Consumer>();
                _byWorkerId.Add(consumer.workerId, list);
            }

            list.Add(consumer);
        }

        public void Remove(Consumer consumer)
        {
            _bySessionTokens.Remove(consumer.sessionToken);
            _byIds.Remove(consumer.id);

            _byWorkerId[consumer.workerId]
               .Remove(consumer);

            if (_byWorkerId[consumer.workerId].Count == 0)
            {
                _byWorkerId.Remove(consumer.workerId);
            }
        }

        public void RemoveAll(Predicate<Consumer> predicate)
        {
            IReadOnlyCollection<KeyValuePair<string, Consumer>> removedCollection =
                _bySessionTokens.RemoveAll(kv => predicate(kv.Value));

            if (removedCollection.Count > 0)
            {
                _byIds.RemoveAll(kv => predicate(kv.Value));

                foreach (List<Consumer> consumers in _byWorkerId.Values)
                {
                    consumers.RemoveAll(predicate);
                }

                _byWorkerId.RemoveAll(kv => kv.Value.Count == 0);
            }
        }

        public Consumer Find(string sessionToken)
        {
            return _bySessionTokens.GetValueOrDefault(sessionToken);
        }

        public Consumer Find(long consumerId)
        {
            return _byIds.GetValueOrDefault(consumerId);
        }

        public int GetCountByWorkerId(string workerId)
        {
            return _byWorkerId.TryGetValue(workerId, out List<Consumer> consumers)
                ? consumers.Count
                : 0;
        }

        public Consumer[] GetConsumersByWorkerId(string workerId)
        {
            return _byWorkerId.TryGetValue(workerId, out List<Consumer> consumers)
                ? consumers.ToArray()
                : Array.Empty<Consumer>();
        }
    }
}
