using System;
using System.Collections.Generic;
using Network.Common.Calls;
using Network.Common.DataTypes;
using Network.ExceptionLogger;
using Utilities.Events;
using Utilities.Network;

namespace Network.Common
{
    class ReceivedMessagesHandler
    {
        public IEventWithException<Action<Exception, uint, object[]>> onRpcException => _onRpcException;

        readonly CallHandlers _callHandlers;
        readonly RpcPacker _rpcPacker;
        readonly RawRpcSender _rawRpcSender;
        readonly EventWithException<Action<Exception, uint, object[]>> _onRpcException;

        public ReceivedMessagesHandler(CallHandlers callHandlers, RpcPacker rpcPacker, RawRpcSender rawRpcSender,
            IExceptionLogger defaultExceptionLogger)
        {
            _callHandlers = callHandlers;
            _rpcPacker = rpcPacker;
            _rawRpcSender = rawRpcSender;
            _onRpcException = new EventWithException<Action<Exception, uint, object[]>>(defaultExceptionLogger.Log);
        }

        public BaseProcedureCall HandleReceivedRpc(ArraySegment<byte> message)
        {
            int messageId = BitConverter.ToInt32(message);

            _rpcPacker.UnpackMethod(
                message[sizeof(int)..],
                out uint methodNameHash,
                out bool withResult,
                out List<object> args
            );

            return withResult
                ? new ProcedureWithResultCall
                {
                    id = messageId,
                    methodNameHash = methodNameHash,
                    args = args
                }
                : new VoidProcedureCall
                {
                    id = messageId,
                    methodNameHash = methodNameHash,
                    args = args
                };
        }

        public BaseProcedureCall HandleReceivedUnreliableRpc(ArraySegment<byte> message)
        {
            _rpcPacker.UnpackMethod(message, out uint methodNameHash, out bool withResult, out List<object> args);

            if (withResult)
            {
                throw new Exception("Unreliable rpc cannot have a result");
            }

            return new UnreliableProcedureCall
            {
                methodNameHash = methodNameHash,
                args = args
            };
        }

        public void HandleResultAck(ArraySegment<byte> message)
        {
            int callId = BitConverter.ToInt32(message);

            if (!_callHandlers.ContainsResultHandler(callId))
            {
                return;
            }

            _callHandlers.SetResultAcked(callId);
        }

        public void HandleReceivedRpcResult(ArraySegment<byte> message)
        {
            int callId = BitConverter.ToInt32(message);

            if (!_callHandlers.ContainsCallHandler(callId))
            {
                return;
            }

            var result = (InternalRpcResult)_rpcPacker.UnpackResult(message[sizeof(int)..]);

            _rawRpcSender.ResultAck(callId);

            if (result.exception != null)
            {
                HandleRpcException(callId, result.exception);
            }
            else
            {
                _callHandlers.SetResult(callId, result.result);
            }
        }

        void HandleRpcException(int callId, Exception exception)
        {
            uint methodHash = _callHandlers.GetMethodHash(callId);
            object[] args = _callHandlers.GetArgs(callId);

            exception.Data["RpcDirection"] = "Outgoing";
            exception.Data["RpcMethodName"] = NetworkHelpers.SafeGetMethodNameByHash(methodHash);

            _callHandlers.SetException(callId, exception);

            _onRpcException.Fire(action => action(exception, methodHash, args));
        }
    }
}
