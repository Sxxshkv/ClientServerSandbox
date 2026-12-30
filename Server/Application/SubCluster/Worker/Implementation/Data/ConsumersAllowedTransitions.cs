using System.Collections.Generic;

namespace SubCluster.Worker.Data
{
    static class Constants
    {
        public static readonly Dictionary<ConsumerState, ConsumerState[]> ConsumerStatesAllowedTransitions =
            new Dictionary<ConsumerState, ConsumerState[]>()
            {
                {
                    ConsumerState.InitNotStarted, new[]
                    {
                        ConsumerState.Initing
                    }
                },
                {
                    ConsumerState.Initing, new[]
                    {
                        ConsumerState.Inited,
                        ConsumerState.Deiniting
                    }
                },
                {
                    ConsumerState.Inited, new[]
                    {
                        ConsumerState.Deiniting
                    }
                },
                {
                    ConsumerState.Deiniting, new[]
                    {
                        ConsumerState.Deinited,
                        ConsumerState.DeinitFailed
                    }
                }
            };
    }
}
