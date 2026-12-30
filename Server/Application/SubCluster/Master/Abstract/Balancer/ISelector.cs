using System.Collections.Generic;

namespace SubCluster.Master.Balancer
{
    public interface ISelector
    {
        T GetBestScoreProvider<T>(IReadOnlyList<T> scoreProviders)
            where T : IScoreProvider;
    }
}
