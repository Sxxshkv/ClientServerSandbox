using System;
using System.Collections;
using System.Collections.Generic;
using Monitoring.Log;
using Network.Common;
using Network.ExceptionLogger;
using Services.Clock;
using Services.Network.LiteNetLibAdapter;
using Services.Processes;
using Services.Serializer.Binary;
using Services.Timer;

namespace Network.Server
{
    public class ConnectionsListener
    {
        readonly ParallelProcessor _parallelProcessor;
        readonly IProcessorDriver _processorDriver;
        readonly IRpcSenderFactory _rpcSenderFactory;
        readonly ITimer _timer;
        readonly IListener _listener;
        readonly Common.DataTypes.Settings _settings;
        readonly Serializer _serializer;
        readonly IExceptionLogger _defaultExceptionLogger;
        ILogger _logger;
        IClock _clock;
        IReadOnlyCollection<IConnectionHandler> _connectionHandlers;
        IReadOnlyCollection<IRequestHandler> _requestHandlers;
        IProcessHandler _connectionProcess;

        public ConnectionsListener(ParallelProcessor parallelProcessor, IProcessorDriver processorDriver,
            IRpcSenderFactory rpcSenderFactory, ITimer timer, IListener listener, Common.DataTypes.Settings settings,
            Serializer serializer, IExceptionLogger defaultExceptionLogger)
        {
            _parallelProcessor = parallelProcessor;
            _processorDriver = processorDriver;
            _rpcSenderFactory = rpcSenderFactory;
            _timer = timer;
            _listener = listener;
            _settings = settings;
            _serializer = serializer;
            _defaultExceptionLogger = defaultExceptionLogger;
        }

        public void StartAcceptingConnectionsProcess(ILogger logger, IClock clock,
            IReadOnlyCollection<IConnectionHandler> connectionHandlers,
            IReadOnlyCollection<IRequestHandler> requestHandlers)
        {
            if (_connectionProcess != null)
            {
                throw new Exception("Attempt to start accepting process twice");
            }

            _logger = logger;
            _clock = clock;
            _connectionHandlers = connectionHandlers;
            _requestHandlers = requestHandlers;

            StartMonitor(TimeSpan.Zero);
        }

        void StartMonitor(TimeSpan initialDelay)
        {
            _connectionProcess = _parallelProcessor.StartProcess(
                () => ConnectionsHandlingProcess(initialDelay),
                exception =>
                {
                    _logger.Log(Severity.Error, new LogData(exception).SetTags("Application"));
                    StartMonitor(TimeSpan.FromSeconds(1));
                }
            );
        }

        public void StopAcceptingConnectionsProcess()
        {
            if (_connectionProcess == null)
            {
                return;
            }

            _connectionProcess.Interrupt();
            _connectionProcess = null;
        }

        IEnumerator ConnectionsHandlingProcess(TimeSpan delay)
        {
            yield return _timer.Delay(delay);

            while (true)
            {
                AcceptClients();
                yield return null;
            }
        }

        void AcceptClients()
        {
            while (_listener.hasNewlyConnectedClients)
            {
                IClient client = _listener.PopClient();

                if (client.stateMachine.state == ClientState.Disconnected)
                {
                    continue;
                }

                var connectionContext = new RpcConnection.Context
                {
                    client = client,
                    processorDriver = _processorDriver,
                    clock = _clock,
                    timer = _timer,
                    settings = _settings,
                    serializer = _serializer,
                    rpcSenderFactory = _rpcSenderFactory,
                    defaultExceptionLogger = _defaultExceptionLogger,
                    connectionHandlers = _connectionHandlers,
                    requestHandlers = _requestHandlers
                };

                var connection = new RpcConnection(connectionContext);
            }
        }
    }
}
