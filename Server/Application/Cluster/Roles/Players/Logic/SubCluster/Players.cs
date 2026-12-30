using Monitoring.Log;
using Player;
using Services.Processes;
using Services.Timer;
using SubCluster.Worker;

namespace Cluster.Roles.Players.Logic.SubCluster
{
    class Players : Worker<Player.Player, InitContext, DeinitContext, ConsumerData>
    {
        public Players(ITimer timer, ILogger logger, ParallelProcessor parallelProcessor,
            IMasterNotifier masterNotifier, IConsumerFactory<Player.Player, InitContext, DeinitContext> consumerFactory)
            : base(
                timer,
                logger,
                parallelProcessor,
                masterNotifier,
                consumerFactory
            ) { }
    }
}
