using System;
using System.Collections.Generic;
using SubCluster.Master.Balancer;

namespace Cluster.Roles.PlayersMaster.Logic
{
    public class BalancerSelector : ISelector
    {
        readonly Random _random;

        public BalancerSelector()
        {
            _random = new Random();
        }

        public T GetBestScoreProvider<T>(IReadOnlyList<T> scoreProviders)
            where T : IScoreProvider
        {
            int count = scoreProviders.Count;

            if (scoreProviders.Count == 0)
            {
                throw new Exception("No available players servers found");
            }

            int index1 = _random.Next(minValue: 0, count);
            int index2 = _random.Next(minValue: 0, count);

            int score1 = scoreProviders[index1].score;
            int score2 = scoreProviders[index2].score;

            return score1 < score2
                ? scoreProviders[index1]
                : scoreProviders[index2];
        }
    }
}
