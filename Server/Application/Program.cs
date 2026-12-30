using System;
using System.Threading;
using Monitoring.Log;
using Services.Clock;
using Services.ExceptionsHandling;
using Services.Network;
using Services.Processes;

namespace Server
{
    class Program
    {
        static ParallelProcessor _parallelProcessor;
        static Services.Network.Network _network;
        static Thread _clockThread;
        static Thread _consoleThread;
        static Cluster.Cluster _cluster;

        public static void Main(string[] args)
        {
            var diContainer = new Services.DI.Container();

            diContainer.RegisterInstance<ILogger>(new ConsoleLogger());

            var clock = new Clock();
            diContainer.RegisterInstance<IClock>(clock);

            _clockThread = new Thread(() => _ = clock.GetTask(Config.clockRate))
            {
                IsBackground = false,
                Name = "ClockThread"
            };

            _clockThread.Start();

            StartMainProcess(diContainer);

            _consoleThread = new Thread(ConsoleThread)
            {
                IsBackground = false,
                Name = "ConsoleThread"
            };

            _consoleThread.Start();
        }

        static void ConsoleThread()
        {
            while (true)
            {
                Console.ReadLine();
            }
        }

        static void StartMainProcess(Services.DI.IContainer diContainer)
        {
            var logger = diContainer.Resolve<ILogger>();
            var clock = diContainer.Resolve<IClock>();

            var timer = new Services.Timer.Timer();
            diContainer.RegisterInstance<Services.Timer.ITimer>(timer);

            var processorDriver = new ProcessorDriver(clock);
            diContainer.RegisterInstance<IProcessorDriver>(processorDriver);

            var defaultExceptionHandler = new ExceptionHandler(logger);
            diContainer.RegisterInstance<IDefaultExceptionHandler>(defaultExceptionHandler);
            diContainer.RegisterInstance<Network.Common.IExceptionHandler>(defaultExceptionHandler);
            diContainer.RegisterInstance<Services.ExceptionHandler.IExceptionHandler>(defaultExceptionHandler);

            var parallelProcessor = new ParallelProcessor(processorDriver, defaultExceptionHandler);
            diContainer.RegisterInstance(parallelProcessor);

            var network = new Services.Network.Network(diContainer);
            diContainer.RegisterInstance<INetwork>(network);

            var cluster = new Cluster.Cluster(diContainer);
            cluster.Initialize();

            network.Start();

            _parallelProcessor = parallelProcessor;
            _network = network;
            _cluster = cluster;
        }

        void Stop()
        {
            _cluster.Deinitialize();
            _network.Deinitialize();
            _parallelProcessor.Destroy();
            _clockThread.Interrupt();
            _consoleThread.Interrupt();
        }
    }
}
