using System;
using System.Collections;
using System.Collections.Generic;
using Network.Common;
using Network.Common.DataTypes;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Services.Clock;
using Services.Processes;
using Services.Timer;
using Utilities.Extentions;
using Utilities.Network;
using Utilities.Operation;
using Utilities.Operation.Extensions;
using Settings = Network.Common.DataTypes.Settings;

namespace Services.Network.Client
{
    public class RpcConnection : BaseRpcConnection
    {
        public class ConnectContext
        {
            public ParallelProcessor connectProcessor;
            public IProcessorDriver processorDriver;
            public IRpcSenderFactory rpcSenderFactory;
            public ITimer timer;
            public IConnector connector;
            public IExceptionLogger defaultExceptionLogger;
            public IClock clock;
            public Settings settings;
            public Serializer.Binary.Serializer serializer;
            public ConnectionConfiguration configuration;
        }

        public class RequestContext
        {
            public ParallelProcessor requestProcessor;
            public IProcessorDriver processorDriver;
            public IClock clock;
            public IExceptionLogger defaultExceptionLogger;
            public Serializer.Binary.Serializer serializer;
            public ITimer timer;
            public IConnector connector;
            public Settings settings;
            public RequestConfiguration configuration;
        }

        class Context : BaseContext { }

        string _handlerName;
        bool _connecting;

        RpcConnection(Context context)
            : base(context) { }

        protected override bool HasCustomMethodHandler(uint methodNameHash)
        {
            return false;
        }

        protected override IEnumerator HandleCustomMethodWithResultCall(int callId, uint methodNameHash,
            List<object> args)
        {
            throw new UnknownMethodException(methodNameHash);
        }

        protected override IEnumerator HandleCustomVoidMethodCall(int callId, uint methodNameHash, List<object> args)
        {
            throw new UnknownMethodException(methodNameHash);
        }

        public static IOperation<TResult> Request<TResult, TProtocol>(RequestContext requestContext,
            string requestMethodName, params object[] args)
        {
            uint requestMethodNameHash = NetworkHelpers.GetMethodHash<TProtocol>(requestMethodName);

            var operation = new Operation<TResult>();

            requestContext.requestProcessor.StartProcess(
                () => RequestProcess(requestContext, operation, requestMethodNameHash, args),
                exception =>
                {
                    exception.Data["RequestMethod"] = NetworkHelpers.GetMethodName<TProtocol>(requestMethodName);
                    operation.SetException(exception);
                }
            );

            return operation;
        }

        public static IConnectOperation Connect<TProtocol>(ConnectContext context, string connectMethodName,
            params object[] args)
            where TProtocol : IRpcConnectionProtocol
        {
            uint connectMethodNameHash = NetworkHelpers.GetMethodHash<TProtocol>(connectMethodName);

            IClient client = context.connector.Connect(
                context.configuration.serverAddress,
                context.settings.transportSettings
            );

            var connectionContext = new Context
            {
                client = client,
                processorDriver = context.processorDriver,
                rpcSenderFactory = context.rpcSenderFactory,
                clock = context.clock,
                settings = context.settings,
                timer = context.timer,
                serializer = context.serializer,
                defaultExceptionLogger = context.defaultExceptionLogger
            };

            var connection = new RpcConnection(connectionContext);

            var operation = new ConnectOperation(connection);

            context.connectProcessor.StartProcess(
                () => ConnectProcess(
                    client,
                    connection,
                    context.timer,
                    context.configuration,
                    connectMethodNameHash,
                    operation,
                    args
                ),
                exception =>
                {
                    exception.Data["ConnectMethod"] = NetworkHelpers.GetMethodName<TProtocol>(connectMethodName);
                    operation.SetException(exception);
                }
            );

            return operation;
        }

        static IEnumerator ConnectProcess(IClient client, RpcConnection connection, ITimer timer,
            ConnectionConfiguration connectionConfiguration, uint connectMethodNameHash, ConnectOperation operation,
            params object[] args)
        {
            yield return AwaitClientConnected(
                client,
                connectionConfiguration.serverAddress,
                connectionConfiguration.timeout,
                timer
            );

            var extendedArgs = new List<object>(args);

            extendedArgs.InsertRange(
                index: 0,
                new object[]
                {
                    connectMethodNameHash
                }
            );

            foreach (IRpcHandler initialRpcHandler in connectionConfiguration.initialRpcHandlers)
            {
                connection.handlers.Add(initialRpcHandler);
            }

            IOperation<object> rpcOperation = connection.rawRpcSender.Rpc<object>(
                NetworkHelpers.ConnectRpcMethodNameHash,
                extendedArgs.ToArray()
            );

            yield return rpcOperation.WaitFinishedProcess();

            if (rpcOperation.isFailed)
            {
                rpcOperation.exception.Rethrow();
                yield break;
            }

            operation.SetFinished();
        }

        static IEnumerator RequestProcess<TResult>(RequestContext context, Operation<TResult> operation,
            uint requestMethodHash, params object[] args)
        {
            IClient client = context.connector.Connect(
                context.configuration.serverAddress,
                context.settings.transportSettings
            );

            yield return AwaitClientConnected(
                client,
                context.configuration.serverAddress,
                context.configuration.connectTimeout,
                context.timer
            );

            var extendedArgs = new List<object>(args);

            extendedArgs.Insert(index: 0, requestMethodHash);

            var connectionContext = new Context
            {
                client = client,
                processorDriver = context.processorDriver,
                rpcSenderFactory = null,
                clock = context.clock,
                settings = context.settings,
                timer = context.timer,
                serializer = context.serializer,
                defaultExceptionLogger = context.defaultExceptionLogger
            };

            var connection = new RpcConnection(connectionContext);

            IOperation<object> rpcOperation = connection.rawRpcSender.Rpc<object>(
                NetworkHelpers.RequestRpcMethodNameHash,
                extendedArgs.ToArray()
            );

            yield return context.timer.WaitWhileWithTimeout(
                () => !rpcOperation.isFinished,
                context.configuration.executeTimeout
            );

            if (!rpcOperation.isFinished)
            {
                throw new RequestTimeOutException();
            }

            if (rpcOperation.isFailed)
            {
                rpcOperation.exception.Rethrow();
                yield break;
            }

            operation.SetResult((TResult)rpcOperation.result);
        }

        static IEnumerator AwaitClientConnected(IClient client, ServerAddress serverAddress, TimeSpan timeout,
            ITimer timer)
        {
            yield return timer.WaitWhileWithTimeout(() => client.stateMachine.state == ClientState.Connecting, timeout);

            if (client.stateMachine.state == ClientState.Disconnected)
            {
                if (client.disconnectData.exception != null)
                {
                    client.disconnectData.exception.Rethrow();
                    yield break;
                }

                throw new ServerUnreachableException(serverAddress); // todo
            }

            if (client.stateMachine.state != ClientState.Connected)
            {
                throw new ServerUnreachableException(serverAddress); // todo
            }
        }
    }
}
