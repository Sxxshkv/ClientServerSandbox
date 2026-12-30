using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Network.Common;
using Network.Common.DataTypes;
using Network.Server.DataTypes;
using Services.Processes;
using Services.Processes.Extensions;
using Utilities.Extentions;
using Utilities.Network;
using Utilities.Operation;

namespace Network.Server
{
    public class RpcConnection : BaseRpcConnection
    {
        public class Context : BaseContext
        {
            public IReadOnlyCollection<IConnectionHandler> connectionHandlers;
            public IReadOnlyCollection<IRequestHandler> requestHandlers;
        }

        readonly IReadOnlyDictionary<uint, IConnectionHandler> _connectionHandlersMap;
        readonly IReadOnlyDictionary<uint, IRequestHandler> _requestHandlersMap;

        public RpcConnection(Context context)
            : base(context)
        {
            var connectionHandlersMap = new Dictionary<uint, IConnectionHandler>();

            foreach (IConnectionHandler connectionHandler in context.connectionHandlers)
            {
                foreach (uint methodHash in connectionHandler.methodHashes)
                {
                    connectionHandlersMap.Add(methodHash, connectionHandler);
                }
            }

            var requestHandlersMap = new Dictionary<uint, IRequestHandler>();

            foreach (IRequestHandler requestHandler in context.requestHandlers)
            {
                foreach (uint methodHash in requestHandler.methodHashes)
                {
                    requestHandlersMap.Add(methodHash, requestHandler);
                }
            }

            _connectionHandlersMap = connectionHandlersMap;
            _requestHandlersMap = requestHandlersMap;
        }

        protected override bool HasCustomMethodHandler(uint methodNameHash)
        {
            return methodNameHash is NetworkHelpers.ConnectRpcMethodNameHash
             || methodNameHash is NetworkHelpers.RequestRpcMethodNameHash;
        }

        protected override IEnumerator HandleCustomMethodWithResultCall(int callId, uint methodNameHash,
            List<object> args)
        {
            switch (methodNameHash)
            {
                case NetworkHelpers.ConnectRpcMethodNameHash:
                    {
                        uint connectMethodHash = (uint)args.ConsumeAt(0);

                        if (!_connectionHandlersMap.TryGetValue(
                            connectMethodHash,
                            out IConnectionHandler connectionHandler
                        ))
                        {
                            throw new ConnectionHandlerNotFoundException(
                                connectMethodHash,
                                _connectionHandlersMap.Keys.ToArray()
                            );
                        }

                        yield return connectionHandler
                           .Connect(this, connectMethodHash, args)
                           .WithExceptionConverter(
                                exception =>
                                {
                                    if (exception is TargetInvocationException targetInvocationException)
                                    {
                                        exception = targetInvocationException.InnerException;
                                    }

                                    return exception;
                                }
                            )
                           .AwaitWithExceptionRethrow();

                        if (stateMachine.state != RpcConnectionState.Disconnected)
                        {
                            yield return rawRpcSender
                               .SuccessResult(callId, result: true)
                               .AwaitWithExceptionRethrow();
                        }

                        yield break;
                    }

                case NetworkHelpers.RequestRpcMethodNameHash:
                    {
                        uint requestMethodHash = (uint)args.ConsumeAt(0);

                        yield return HandleRequest(callId, requestMethodHash, args);

                        yield break;
                    }

                default:
                    throw new Exception("Unknown method name")
                    {
                        Data =
                        {
                            { "MethodNameHash", methodNameHash }
                        }
                    };
            }
        }

        protected override IEnumerator HandleCustomVoidMethodCall(int callId, uint methodNameHash, List<object> args)
        {
            switch (methodNameHash)
            {
                case NetworkHelpers.ConnectRpcMethodNameHash:
                    throw new Exception(
                        $"{NetworkHelpers.ConnectRpcMethodNameHash} must be {nameof(ProcedureWithResultCall)}"
                    );

                case NetworkHelpers.RequestRpcMethodNameHash:
                    throw new Exception(
                        $"{NetworkHelpers.RequestRpcMethodNameHash} must be {nameof(ProcedureWithResultCall)}"
                    );

                default:
                    throw new Exception("Unknown method name")
                    {
                        Data =
                        {
                            { "MethodNameHash", methodNameHash }
                        }
                    };
            }
        }

        IEnumerator HandleRequest(int callId, uint requestMethodHash, List<object> connectionArgs)
        {
            if (!_requestHandlersMap.TryGetValue(requestMethodHash, out IRequestHandler requestHandler))
            {
                throw new RequestHandlerNotFoundException(requestMethodHash);
            }

            IOperation<object> connectOperation = requestHandler.Execute(requestMethodHash, connectionArgs);

            yield return connectOperation.AwaitWithExceptionRethrow();

            if (stateMachine.state != RpcConnectionState.Disconnected)
            {
                yield return rawRpcSender
                   .SuccessResult(callId, connectOperation.result)
                   .AwaitWithExceptionRethrow();
            }

            if (stateMachine.state != RpcConnectionState.Disconnected)
            {
                DisconnectInternal(DefaultDisconnectCodes.NoError);
            }
        }
    }
}
