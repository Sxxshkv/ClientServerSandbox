using System;
using System.Collections;
using Common.Protocols.Player.ClientInitializer;
using Monitoring.Log;
using Network.Common;
using Player.PlayerTransaction;
using Services.Processes;
using SubCluster.Worker;

namespace Player
{
    public class Player : BaseConsumer<InitContext, DeinitContext>
    {
        readonly Services.DI.IContainer _playerDiContainer;
        readonly PlayerSerialProcessor _playerSerialProcessor;
        readonly PlayerParallelProcessor _playerParallelProcessor;
        readonly ILogger _logger;

        public Player(Services.DI.IContainer diContainer, long playerId, ExceptionHandler defaultExceptionHandler,
            ParallelProcessor stateTransitionsProcessor, DateTime creationUtc)
            : base(stateTransitionsProcessor, defaultExceptionHandler, playerId, creationUtc)
        {
            defaultExceptionHandler.AddDetailsPair("PlayerId", playerId);

            var processorDriver = diContainer.Resolve<IProcessorDriver>();

            _playerDiContainer = new Services.DI.Container(diContainer);

            _playerParallelProcessor = new PlayerParallelProcessor(processorDriver, defaultExceptionHandler);
            _playerSerialProcessor = new PlayerSerialProcessor(processorDriver, defaultExceptionHandler);
            _playerDiContainer.RegisterInstance(_playerParallelProcessor);
            _playerDiContainer.RegisterInstance(_playerSerialProcessor);

            _logger = diContainer.Resolve<ILogger>();

            _playerSerialProcessor.SetQueueDispatchingPaused(true);
        }

        protected override IEnumerator InitingProcessInternal(InitContext initContext)
        {
            yield return Init(initContext);

            _playerSerialProcessor.SetQueueDispatchingPaused(false);
        }

        protected override IEnumerator DeinitingProcessInternal(DeinitContext deinitContext)
        {
            //TODO: handle last serial operation
            // send analytics or smth

            _playerSerialProcessor.Destroy();
            _playerParallelProcessor.Destroy();

            foreach (IDeinitializable deinitializableComponent in _playerDiContainer
               .GetRegisteredInstancesAs<IDeinitializable>())
            {
                deinitializableComponent.Deinitialize();
            }

            _playerDiContainer.Dispose();

            yield break;
        }

        IEnumerator Init(InitContext initContext)
        {
            IRpcConnection connection = initContext.connection;
            _playerDiContainer.RegisterInstance(connection);

            // yield return load player data from DB

            // Init and register player's components

            _playerDiContainer.RegisterInstance<IPlayerTransactionsFactory>(
                new PlayerTransactionsFactory(initContext.connection)
            );

            _playerDiContainer.RegisterInstance(new Messenger.PlayerComponent(_playerDiContainer));

            // yield return RuntimeMigration

            // yield return Handle offline

            var clientInitializer = new ClientInitializer.ClientInitializer(
                _playerDiContainer,
                connection.GetSender<IClient.ISender>()
            );

            clientInitializer.SendInitialRpc();

            _logger.Log(Severity.Info, new LogData("Player initialized"));

            yield break;
        }
    }
}
