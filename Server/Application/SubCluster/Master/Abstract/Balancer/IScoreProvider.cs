namespace SubCluster.Master.Balancer
{
    public interface IScoreProvider
    {
        int score { get; }
    }
}
