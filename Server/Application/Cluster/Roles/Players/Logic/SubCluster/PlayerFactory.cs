using System;
using Player;
using Services.Processes;
using SubCluster.Worker;

namespace Cluster.Roles.Players.Logic.SubCluster
{
    class PlayerFactory : IConsumerFactory<Player.Player, InitContext, DeinitContext>
    {
        readonly Services.DI.IContainer _diContainer;

        public PlayerFactory(Services.DI.IContainer diContainer)
        {
            _diContainer = diContainer;
        }

        public Player.Player Create(InitContext initContext, long playerId, DateTime creationUtc, string sessionToken)
        {
            initContext.connection.AddDetail("PlayerId", playerId);

            var consumerStateTransitionProcessor = new ParallelProcessor(_diContainer.Resolve<IProcessorDriver>());

            var playerSession = new Player.Player(
                _diContainer,
                playerId,
                initContext.defaultExceptionHandler,
                consumerStateTransitionProcessor,
                creationUtc
            );

            return playerSession;
        }
    }
}
