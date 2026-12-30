using System;
using System.Threading;
using Client.Scenarios;
using Monitoring.Log;
using Services.Clock;
using Services.DI;
using Services.ExceptionHandler;
using Services.ExceptionsHandling;
using Services.Processes;
using ITimer = Services.Timer.ITimer;
using Timer = Services.Timer.Timer;

namespace Client
{
    class Program
    {
        static ParallelProcessor _parallelProcessor;
        static Services.Network.Component _network;
        static Thread _clockThread;
        static Thread _consoleThread;

        public static void Main(string[] args)
        {
            var diContainer = new Container();

            diContainer.RegisterInstance<ILogger>(new ConsoleLogger());

            var messageContainer = new Services.InputMessageContainer.Component();
            diContainer.RegisterInstance(messageContainer);

            var clock = new Clock();
            diContainer.RegisterInstance<IClock>(clock);

            _clockThread = new Thread(() => _ = clock.GetTask(Config.clockRate))
            {
                IsBackground = false,
                Name = "ClockThread"
            };

            _clockThread.Start();

            StartMainProcess(diContainer);

            _consoleThread = new Thread(() => ConsoleThread(diContainer))
            {
                IsBackground = false,
                Name = "ConsoleThread"
            };

            _consoleThread.Start();
        }

        static void ConsoleThread(IContainer container)
        {
            Services.InputMessageContainer.IWriter messageWriter = container.Resolve<Services.InputMessageContainer.Component>()
               .writer;

            while (true)
            {
                string message = Console.ReadLine();

                messageWriter.WriteMessage(message);
            }
        }

        static void StartMainProcess(IContainer diContainer)
        {
            var logger = diContainer.Resolve<ILogger>();
            var clock = diContainer.Resolve<IClock>();

            var timer = new Timer();
            diContainer.RegisterInstance<ITimer>(timer);

            var processorDriver = new ProcessorDriver(clock);
            diContainer.RegisterInstance<IProcessorDriver>(processorDriver);

            var defaultExceptionHandler = new ExceptionHandler(logger);
            diContainer.RegisterInstance<IDefaultExceptionHandler>(defaultExceptionHandler);
            diContainer.RegisterInstance<Network.Common.IExceptionHandler>(defaultExceptionHandler);
            diContainer.RegisterInstance<IExceptionHandler>(defaultExceptionHandler);

            var parallelProcessor = new ParallelProcessor(processorDriver, defaultExceptionHandler);
            diContainer.RegisterInstance(parallelProcessor);

            var network = new Services.Network.Component(diContainer);
            diContainer.RegisterInstance<Services.Network.INetwork>(network);

            var localAccount = new Services.LocalAccount.Component();

            var authorizationServer = new Servers.Authorization.Authorization(
                diContainer,
                Config.network.playerAuthorizationServerHost,
                localAccount.model,
                localAccount.controller
            );

            var playersServer = new Servers.Players.Players(
                diContainer,
                Config.playerContextAwaitingTimeout,
                localAccount.model
            );

            new RootScenarioRunner(diContainer, authorizationServer, playersServer).Run();

            _parallelProcessor = parallelProcessor;
            _network = network;
        }

        void Stop()
        {
            _network.Deinitialize();
            _parallelProcessor.Destroy();
            _clockThread.Interrupt();
            _consoleThread.Interrupt();
        }
    }
}
