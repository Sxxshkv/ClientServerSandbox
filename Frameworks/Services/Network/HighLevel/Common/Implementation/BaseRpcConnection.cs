using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Network.Common.Calls;
using Network.Common.DataTypes;
using Network.Common.Extensions;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Services.Clock;
using Services.Processes;
using Services.Processes.Extensions;
using Services.Serializer.Binary;
using Services.Timer;
using Utilities.Events;
using Utilities.Network;
using Utilities.Operation;
using Utilities.Operation.Extensions;
using Utilities.StateMachine;
using DisconnectReason = Network.Common.DataTypes.DisconnectReason;
using Settings = Network.Common.DataTypes.Settings;

namespace Network.Common
{
    public abstract class BaseRpcConnection : IRpcConnection
    {
        public abstract class BaseContext
        {
            public IClient client;
            public IProcessorDriver processorDriver;
            public IClock clock;
            public ITimer timer;
            public Settings settings;
            public Serializer serializer;
            public IRpcSenderFactory rpcSenderFactory;
            public IExceptionLogger defaultExceptionLogger;
        }

        public event Action<IOperation, uint> onRpcProcessingStarted;

        public string id => _id;
        public TimeSpan timeSinceLastActivity => _client.timeSinceLastActivity;
        public IStateMachine<RpcConnectionState> stateMachine => _stateMachine;
        public BaseDisconnectData disconnectData => _disconnectData;
        public IEventWithException<Action<Exception>> onUnhandledException => _onUnhandledException;
        public IEventWithException<Action<Exception>> onRpcException => _onRpcException;
        public IHandlers handlers => _rpcHandlers;
        protected IRawRpcSender rawRpcSender => _rawRpcSender;

        readonly string _id;
        readonly IRpcSenderFactory _rpcSenderFactory;
        readonly ParallelProcessor _parallelProcessor;
        readonly List<BaseProcedureCall> _batch;
        readonly Dictionary<string, object> _details;
        readonly StateMachine<RpcConnectionState> _stateMachine;
        readonly IClock _clock;
        readonly Settings _settings;
        readonly ITimer _timer;
        readonly EventWithException<Action<Exception>> _onUnhandledException;
        readonly EventWithException<Action<Exception>> _onRpcException;
        readonly CallHandlers _callHandlers;
        readonly RawRpcSender _rawRpcSender;
        readonly ReceivedMessagesHandler _receivedMessagesHandler;
        readonly IClient _client;
        readonly RpcHandlers _rpcHandlers;
        TimeSpan _lastMonitorUpdateTimestamp;
        IProcessHandler _disconnectProcess;
        bool _processingBatch;
        DisconnectRequest _disconnectRequest;
        BaseDisconnectData _disconnectData;

        protected BaseRpcConnection(BaseContext baseContext)
        {
            Validate(baseContext.client);

            string id = Guid.Guid.Generate();

            var rpcHandlers = new RpcHandlers();
            var details = new Dictionary<string, object>();
            var batch = new List<BaseProcedureCall>();
            var methodExecutionProcesses = new List<IProcessHandler>();

            var onUnhandledException =
                new EventWithException<Action<Exception>>(baseContext.defaultExceptionLogger.Log);

            var onRpcException = new EventWithException<Action<Exception>>(baseContext.defaultExceptionLogger.Log);
            var rpcPacker = new RpcPacker(baseContext.serializer);

            var callHandlers = new CallHandlers(baseContext.timer, baseContext.settings.rpcResultTimeout);

            var rawRpcSender = new RawRpcSender(callHandlers, rpcPacker, baseContext.client);

            var receivedMessagesHandler = new ReceivedMessagesHandler(
                callHandlers,
                rpcPacker,
                rawRpcSender,
                baseContext.defaultExceptionLogger
            );

            var stateMachine = new StateMachine<RpcConnectionState>(
                baseContext.client.stateMachine.state switch
                {
                    ClientState.Connecting => RpcConnectionState.Connecting,
                    ClientState.Connected => RpcConnectionState.Connected,
                    _ => throw new InvalidClientStateException(baseContext.client.stateMachine.state)
                },
                new[]
                {
                    (RpcConnectionState.Connecting, RpcConnectionState.Connected),
                    (RpcConnectionState.Connecting, RpcConnectionState.Disconnecting),
                    (RpcConnectionState.Connecting, RpcConnectionState.Disconnected),
                    (RpcConnectionState.Connected, RpcConnectionState.Disconnecting),
                    (RpcConnectionState.Connected, RpcConnectionState.Disconnected),
                    (RpcConnectionState.Disconnecting, RpcConnectionState.Disconnected)
                }
            );

            var parallelProcessor = new ParallelProcessor(baseContext.processorDriver);

            _id = id;
            _rpcHandlers = rpcHandlers;
            _details = details;
            _batch = batch;
            _onUnhandledException = onUnhandledException;
            _onRpcException = onRpcException;
            _callHandlers = callHandlers;
            _rawRpcSender = rawRpcSender;
            _receivedMessagesHandler = receivedMessagesHandler;
            _parallelProcessor = parallelProcessor;
            _client = baseContext.client;
            _rpcSenderFactory = baseContext.rpcSenderFactory;
            _clock = baseContext.clock;
            _settings = baseContext.settings;
            _timer = baseContext.timer;
            _stateMachine = stateMachine;

            _client.onUnhandledException.Subscribe(OnUnhandledException, OnInternalException);
            _client.stateMachine.onStateChanged.Subscribe(OnClientStateChanged, OnInternalException);
            _receivedMessagesHandler.onRpcException.Subscribe(OnRpcException, OnInternalException);
            _rawRpcSender.onRpcProcessingStarted.Subscribe(OnRpcProcessingStarted, OnInternalException);
            _clock.onTick.Subscribe(AsyncHandlersMonitorTick, OnInternalException);
            _clock.onTick.Subscribe(ReceiveProcessTick, OnInternalException);
        }

        void IRpcConnection.Disconnect(ICode code, byte[] data)
        {
            if (_stateMachine.state == RpcConnectionState.Disconnecting
             || _stateMachine.state == RpcConnectionState.Disconnected)
            {
                return;
            }

            if (code == null)
            {
                throw new ArgumentNullException(nameof(code));
            }

            DisconnectInternal(code, data);
        }

        protected void DisconnectInternal(ICode errorCode, byte[] data = null)
        {
            DisconnectInternal(DisconnectRequest.NewDisconnectCalled(errorCode, data));
        }

        void DisconnectInternal(DisconnectRequest disconnectRequest)
        {
            if (_client.stateMachine.state != ClientState.Disconnecting
             && _client.stateMachine.state != ClientState.Disconnected)
            {
                _stateMachine.SetState(RpcConnectionState.Disconnecting);

                _disconnectRequest = disconnectRequest;

                _client.Disconnect(disconnectRequest.dataToSend);
            }
            else if (disconnectRequest.exception != null)
            {
                _onUnhandledException.Fire(action => action(disconnectRequest.exception));
            }
        }

        void SetDisconnected(BaseDisconnectData data)
        {
            if (_stateMachine.state == RpcConnectionState.Disconnected)
            {
                throw new Exception("Attempt to disconnect twice");
            }

            _disconnectData = data;

            _rpcHandlers.Clear();

            _clock.onTick.Unsubscribe(ReceiveProcessTick);
            _clock.onTick.Unsubscribe(AsyncHandlersMonitorTick);
            _rawRpcSender.onRpcProcessingStarted.Unsubscribe(OnRpcProcessingStarted);
            _receivedMessagesHandler.onRpcException.Unsubscribe(OnRpcException);
            _client.stateMachine.onStateChanged.Unsubscribe(OnClientStateChanged);
            _client.onUnhandledException.Unsubscribe(OnUnhandledException);

            _callHandlers.Clear();
            _parallelProcessor.Destroy();

            _processingBatch = false;
            _batch.Clear();

            _stateMachine.SetState(RpcConnectionState.Disconnected);
        }

        void OnUnhandledException(Exception exception)
        {
            _onUnhandledException.Fire(action => action(exception));
        }

        public IOperation SendBatch(RpcBatch batch)
        {
            (uint, object[])[] rpcs = batch.Seal();

            if (batch.Count == 1)
            {
                (uint, object[]) rpc = rpcs[0];
                return _rawRpcSender.Rpc(rpc.Item1, rpc.Item2);
            }

            var operation = new Operation();

            _parallelProcessor.StartProcess(() => SendBatchProcess(rpcs, operation), ex => operation.SetException(ex));

            return operation;
        }

        public void AddDetail(string key, object value)
        {
            _details.Add(key, value);
        }

        public TSenderProtocol GetSender<TSenderProtocol>()
            where TSenderProtocol : IRpcSender
        {
            return _rpcSenderFactory.GetSender<TSenderProtocol>(_rawRpcSender);
        }

        protected abstract bool HasCustomMethodHandler(uint methodNameHash);

        protected abstract IEnumerator HandleCustomMethodWithResultCall(int callId, uint methodNameHash,
            List<object> args);

        protected abstract IEnumerator HandleCustomVoidMethodCall(int callId, uint methodNameHash, List<object> args);

        void HandleProcedureCall(BaseProcedureCall baseProcedureCall)
        {
            if (_processingBatch)
            {
                _batch.Add(baseProcedureCall);
            }
            else
            {
                ExecuteProcedureCall(baseProcedureCall);
            }
        }

        void EndBatch()
        {
            if (!_processingBatch)
            {
                throw new Exception("EndBatch received without preceding BeginBatch");
            }

            foreach (BaseProcedureCall call in _batch)
            {
                ExecuteProcedureCall(call);

                if (!_processingBatch)
                {
                    return;
                }
            }

            _batch.Clear();
            _processingBatch = false;
        }

        void BeginBatch()
        {
            if (_processingBatch)
            {
                throw new Exception("BeginBatch received before previous batch was ended");
            }

            _processingBatch = true;
        }

        void OnRpcProcessingStarted(IOperation operation, uint methodHash)
        {
            onRpcProcessingStarted?.Invoke(operation, methodHash);
        }

        IEnumerator SendBatchProcess((uint, object[])[] rpcs, Operation operation)
        {
            IOperation[] operations = _rawRpcSender.SendBatch(rpcs);

            yield return operations.WaitAllFinishedProcesses();

            IOperation failedOperation = operations.FirstOrDefault(op => op.isFailed);

            if (failedOperation != null)
            {
                throw new Exception("Batch execution failed", failedOperation.exception);
            }

            operation.SetFinished();
        }

        void ReceiveProcessTick()
        {
            HandleReceivedMessages();
        }

        void HandleReceivedMessages()
        {
            while (_client.hasReceivedMessages)
            {
                ArraySegment<byte> message = _client.PeekMessage();

                HandleReceivedMessage(message);

                _client.PopMessage();
            }
        }

        void HandleReceivedMessage(ArraySegment<byte> message)
        {
            var messageType = (MessageType)message[0];
            ArraySegment<byte> rawMessage = message[1..];

            switch (messageType)
            {
                case MessageType.BeginBatch:
                    BeginBatch();
                    break;

                case MessageType.EndBatch:
                    EndBatch();
                    break;

                case MessageType.Rpc:
                    BaseProcedureCall call = _receivedMessagesHandler.HandleReceivedRpc(rawMessage);
                    HandleProcedureCall(call);
                    break;

                case MessageType.UnreliableRpc:
                    BaseProcedureCall unreliableCall = _receivedMessagesHandler.HandleReceivedUnreliableRpc(rawMessage);
                    HandleProcedureCall(unreliableCall);
                    break;

                case MessageType.Result:
                    _receivedMessagesHandler.HandleReceivedRpcResult(rawMessage);
                    break;

                case MessageType.ResultAck:
                    _receivedMessagesHandler.HandleResultAck(rawMessage);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        void ExecuteProcedureCall(BaseProcedureCall procedureCall)
        {
            switch (procedureCall)
            {
                case ProcedureWithResultCall procedureWithResultCall:
                    {
                        _parallelProcessor.StartProcess(
                            () => OnMethodWithResultCalled(
                                procedureWithResultCall.id,
                                procedureWithResultCall.methodNameHash,
                                procedureWithResultCall.args
                            ),
                            exception => OnLocalRpcException(
                                procedureWithResultCall.id,
                                procedureWithResultCall.methodNameHash,
                                procedureWithResultCall.args.ToArray(),
                                exception
                            )
                        );

                        break;
                    }

                case VoidProcedureCall voidProcedureCall:
                    {
                        _parallelProcessor.StartProcess(
                            () => OnVoidMethodCalled(
                                voidProcedureCall.id,
                                voidProcedureCall.methodNameHash,
                                voidProcedureCall.args
                            ),
                            exception => OnLocalRpcException(
                                voidProcedureCall.id,
                                voidProcedureCall.methodNameHash,
                                voidProcedureCall.args.ToArray(),
                                exception
                            )
                        );

                        break;
                    }

                case UnreliableProcedureCall unreliableProcedureCall:
                    {
                        try
                        {
                            _rpcHandlers
                               .Get(unreliableProcedureCall.methodNameHash)
                               .ExecuteSyncVoidMethod(
                                    unreliableProcedureCall.methodNameHash,
                                    unreliableProcedureCall.args
                                );
                        }
                        catch (Exception exception)
                        {
                            OnLocalRpcException(
                                callId: null,
                                unreliableProcedureCall.methodNameHash,
                                unreliableProcedureCall.args.ToArray(),
                                exception
                            );
                        }

                        break;
                    }

                default:
                    throw new UnknownCallException(procedureCall);
            }
        }

        void OnClientStateChanged(ClientState newState)
        {
            switch (newState)
            {
                case ClientState.Connecting:
                    _stateMachine.SetState(RpcConnectionState.Connecting);
                    break;

                case ClientState.Connected:
                    _stateMachine.SetState(RpcConnectionState.Connected);
                    break;

                case ClientState.Disconnecting:
                    if (_stateMachine.state != RpcConnectionState.Disconnecting)
                    {
                        _stateMachine.SetState(RpcConnectionState.Disconnecting);
                    }

                    break;

                case ClientState.Disconnected:
                    OnInnerClientDisconnected();
                    break;

                default:
                    throw new Exception("Unknown connection state");
            }
        }

        void OnInnerClientDisconnected()
        {
            BaseDisconnectData disconnectData;

            if (_disconnectRequest != null)
            {
                disconnectData = _disconnectRequest.reason switch
                {
                    DisconnectReason.DisconnectCalled => new DisconnectWithCode(
                        code: _disconnectRequest.dataToSend[0],
                        payload: _disconnectRequest.dataToSend.Length > 0
                            ? _disconnectRequest.dataToSend[1..]
                            : ArraySegment<byte>.Empty
                    ),
                    DisconnectReason.InternalError => new DisconnectWithException(_disconnectRequest.exception),
                    _ => null
                };
            }
            else if (_client.disconnectData.exception != null)
            {
                disconnectData = new DisconnectWithException(_client.disconnectData.exception);
            }
            else
            {
                var disconnectReason = (DisconnectReason)_client.disconnectData.receivedData[0];

                disconnectData = disconnectReason switch
                {
                    DisconnectReason.DisconnectCalled => new DisconnectWithCode(
                        code: _client.disconnectData.receivedData[1],
                        payload: _client.disconnectData.receivedData.Length > 1
                            ? _client.disconnectData.receivedData[2..]
                            : ArraySegment<byte>.Empty
                    ),
                    DisconnectReason.InternalError => new DisconnectWithException(new RemoteInternalErrorException()),
                    _ => null
                };
            }

            disconnectData ??= new DisconnectWithException(new UnknownDisconnectException());

            SetDisconnected(disconnectData);
        }

        void OnLocalRpcException(int? callId, uint methodNameHash, object[] args, Exception exception)
        {
            if (exception is TargetInvocationException targetInvocationException)
            {
                exception = targetInvocationException.InnerException!;
            }

            if (callId.HasValue
             && _stateMachine.state != RpcConnectionState.Disconnecting
             && _stateMachine.state != RpcConnectionState.Disconnected)
            {
                _rawRpcSender.ErrorResult(callId.Value, exception.ToProtocolException());
            }

            exception.Data["RpcDirection"] = "Incoming";

            OnRpcException(exception, methodNameHash, args);
        }

        IEnumerator OnMethodWithResultCalled(int callId, uint methodNameHash, List<object> args)
        {
            if (HasCustomMethodHandler(methodNameHash))
            {
                yield return HandleCustomMethodWithResultCall(callId, methodNameHash, args);

                yield break;
            }

            IOperation<object> operation = _rpcHandlers
               .Get(methodNameHash)
               .ExecuteMethodWithResult(methodNameHash, args);

            yield return operation.AwaitWithExceptionRethrow();

            if (_stateMachine.state != RpcConnectionState.Disconnecting
             && _stateMachine.state != RpcConnectionState.Disconnected)
            {
                yield return _rawRpcSender
                   .SuccessResult(callId, operation.result)
                   .AwaitWithExceptionRethrow();
            }
        }

        IEnumerator OnVoidMethodCalled(int callId, uint methodNameHash, List<object> args)
        {
            if (HasCustomMethodHandler(methodNameHash))
            {
                yield return HandleCustomVoidMethodCall(callId, methodNameHash, args);

                yield break;
            }

            yield return _rpcHandlers
               .Get(methodNameHash)
               .ExecuteVoidMethod(methodNameHash, args)
               .AwaitWithExceptionRethrow();

            if (_stateMachine.state != RpcConnectionState.Disconnecting
             && _stateMachine.state != RpcConnectionState.Disconnected)
            {
                _rawRpcSender.SuccessResult(callId, result: true);
            }
        }

        void AsyncHandlersMonitorTick()
        {
            TimeSpan now = _timer.timestamp;

            if (now >= _lastMonitorUpdateTimestamp + _settings.rpcResultTimeoutMonitorPeriod)
            {
                _lastMonitorUpdateTimestamp = now;

                _callHandlers.RefreshExpiration();
            }
        }

        void OnInternalException(Exception exception)
        {
            exception.Data["ConnectionDetails"] = _details;

            if (_stateMachine.state != RpcConnectionState.Disconnecting
             && _stateMachine.state != RpcConnectionState.Disconnected)
            {
                DisconnectInternal(DisconnectRequest.NewInternalError(exception));
            }
            else
            {
                _onUnhandledException.Fire(action => action(exception));
            }
        }

        void OnRpcException(Exception exception, uint methodNameHash, object[] args)
        {
            args ??= Array.Empty<object>();

            exception.Data["ConnectionDetails"] = _details;
            exception.Data["MethodName"] = NetworkHelpers.SafeGetMethodNameByHash(methodNameHash);
            exception!.Data["RpcArgs"] = $"({string.Join(", ", args)})";

            _onRpcException.Fire(action => action(exception));
        }

        void Validate(IClient client)
        {
            switch (client.stateMachine.state)
            {
                case ClientState.Connecting:
                case ClientState.Connected:
                    break;

                case ClientState.Disconnected:
                default:
                    throw new InvalidClientStateException(client.stateMachine.state);
            }
        }
    }
}
