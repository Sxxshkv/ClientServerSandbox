using System;
using System.Collections;
using Client.Player;
using Client.Servers.Players.DataTypes;
using Client.Servers.Players.Interface;
using Client.Services.HostResolver;
using Client.Services.Network;
using Common.Protocols.Connections.Players;
using Common.Protocols.Exceptions;
using Common.Protocols.Player.ClientInitializer;
using Monitoring.Log;
using Network.Common;
using Network.Common.DataTypes;
using Services.DI;
using Services.Network.LiteNetLibAdapter;
using Services.Processes;
using Services.Timer;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Client.Servers.Players
{
    public class Players
    {
        readonly TimeSpan _initializationTimeout;
        readonly SerialProcessor _serialProcessor;
        readonly IContainer _diContainer;
        readonly INetwork _network;
        readonly ILogger _logger;
        readonly ParallelProcessor _parallelProcessor;
        readonly Services.LocalAccount.IModel _localAccountModel;
        readonly ITimer _timer;
        IRpcConnection _connection;
        bool _isSelfDisconnected;
        IContainer _playerDiContainer;

        public Players(IContainer diContainer, TimeSpan playerContextAwaitingTimeout,
            Services.LocalAccount.IModel localAccountModel)
        {
            IProcessorDriver processorDriver = diContainer.Resolve<IProcessorDriver>();
            IDefaultExceptionHandler processDefaultExceptionHandler = diContainer.Resolve<IDefaultExceptionHandler>();

            var serialProcessor = new SerialProcessor(processorDriver, processDefaultExceptionHandler);

            _diContainer = diContainer;
            _serialProcessor = serialProcessor;
            _initializationTimeout = playerContextAwaitingTimeout;
            _network = diContainer.Resolve<INetwork>();
            _logger = diContainer.Resolve<ILogger>();
            _parallelProcessor = diContainer.Resolve<ParallelProcessor>();
            _timer = diContainer.Resolve<ITimer>();
            _localAccountModel = localAccountModel;
        }

        public IOperation<IContainer> Connect(Host host, string sessionToken)
        {
            var operation = new Operation<IContainer>();

            _parallelProcessor.StartProcess(
                () => ConnectProcess(operation, host, sessionToken),
                operation.SetException
            );

            return operation;
        }

        public void Deinitialize()
        {
            if (_connection != null
             && _connection.stateMachine.state != RpcConnectionState.Disconnected)
            {
                _isSelfDisconnected = true;

                // TODO: Check for exception. If deinitialize by exception - use code InternalError
                _connection.Disconnect(IConnection.DisconnectCodes.NoError);
            }
        }

        IEnumerator ConnectProcess(Operation<IContainer> operation, Host host, string sessionToken)
        {
            var hostResolver = new HostResolver(_parallelProcessor, host);
            yield return hostResolver.operation.WaitFinishedProcess();

            if (hostResolver.operation.isFailed)
            {
                hostResolver.operation.exception.Rethrow();
                yield break;
            }

            ServerAddress serverAddress = hostResolver.operation.result;

            var initialRpcHandler = new InitializerRpcHandler(_serialProcessor, OnInitializeRpcCalled);

            var connector = _network.CreateConnector<IConnection.IInitiator>(
                serverAddress,
                new IRpcHandler[]
                {
                    initialRpcHandler
                }
            );

            IConnectOperation connectOperation = connector.Connect(sessionToken);

            _connection = connectOperation.connection;
            _connection.AddDetail("PublicPlayerId", _localAccountModel.publicPlayerId);

            _connection.stateMachine.onStateChanged.Subscribe(OnConnectionStateChanged, LogException);
            _connection.onRpcException.Subscribe(OnConnectionException, LogException);
            _connection.onUnhandledException.Subscribe(OnConnectionException, LogException);

            yield return connectOperation.WaitFinishedProcess();

            if (connectOperation.isFailed)
            {
                connectOperation.exception.Rethrow();
                yield break;
            }

            _logger.Log(Severity.Info, new LogData("Player connected"));

            yield return _timer.WaitWhileWithTimeout(() => _playerDiContainer == null, _initializationTimeout);

            if (_playerDiContainer == null)
            {
                throw new InitializationTimeoutException();
            }

            operation.SetResult(_playerDiContainer);
        }

        void OnConnectionStateChanged(RpcConnectionState newState)
        {
            if (newState == RpcConnectionState.Disconnected)
            {
                _connection.stateMachine.onStateChanged.Unsubscribe(OnConnectionStateChanged);

                OnPlayerDisconnected();
            }
        }

        void OnInitializeRpcCalled(ServerContext serverContext)
        {
            _playerDiContainer =
                new Player.Initializer(_connection, _diContainer, _serialProcessor).Initialize(serverContext);
        }

        void OnPlayerDisconnected()
        {
            if (_playerDiContainer != null)
            {
                _playerDiContainer.Dispose();
                _playerDiContainer = null;
            }

            _connection = null;

            if (!_isSelfDisconnected)
            {
                _logger.Log(Severity.Error, new LogData("Player disconnected"));
            }
        }

        void LogException(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception));
        }

        void OnConnectionException(Exception exception)
        {
            if (exception is SoftProtocolException)
            {
                return;
            }

            _connection.onUnhandledException.Unsubscribe(OnConnectionException);
            _connection.onRpcException.Unsubscribe(OnConnectionException);

            if (_connection.stateMachine.state != RpcConnectionState.Disconnected)
            {
                _connection.stateMachine.onStateChanged.Unsubscribe(OnConnectionStateChanged);

                _connection.Disconnect(IConnection.DisconnectCodes.InternalError);
            }

            OnPlayerDisconnected();
        }
    }
}
