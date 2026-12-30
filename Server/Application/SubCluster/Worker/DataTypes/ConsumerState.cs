namespace SubCluster.Worker
{
    public enum ConsumerState
    {
        InitNotStarted,
        Initing,
        Inited,
        Deiniting,
        Deinited,
        DeinitFailed
    }
}
