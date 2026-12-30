using System;
using System.Collections.Generic;
using System.Linq;
using Utilities.Extentions;

namespace SubCluster.Worker.Data
{
    class CandidatesRepository<TConsumerData>
        where TConsumerData : IConsumerData
    {
        public IReadOnlyDictionary<string, Candidate<TConsumerData>> bySessionToken => _bySessionToken;

        readonly Dictionary<string, Candidate<TConsumerData>> _bySessionToken;

        public CandidatesRepository()
        {
            _bySessionToken = new Dictionary<string, Candidate<TConsumerData>>();
        }

        public void Add(TConsumerData consumerData, TimeSpan expirationTimestamp)
        {
            _bySessionToken.Add(
                consumerData.sessionToken,
                new Candidate<TConsumerData>(consumerData, expirationTimestamp)
            );
        }

        public void Remove(string sessionToken)
        {
            _bySessionToken.Remove(sessionToken);
        }

        public List<string> RemoveAll(Predicate<Candidate<TConsumerData>> predicate)
        {
            IReadOnlyCollection<KeyValuePair<string, Candidate<TConsumerData>>> removedCollection =
                _bySessionToken.RemoveAll(kv => predicate(kv.Value));

            return removedCollection
              ?.Select(kv => kv.Key)
               .ToList();
        }
    }
}
