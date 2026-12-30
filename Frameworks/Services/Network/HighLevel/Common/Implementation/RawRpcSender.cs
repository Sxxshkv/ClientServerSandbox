using System;
using System.Linq;
using Network.Common.Calls;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Utilities.Events;
using Utilities.Network;
using Utilities.Operation;

namespace Network.Common
{
    class RawRpcSender : IRawRpcSender
    {
        public IEventWithException<Action<IOperation, uint>> onRpcProcessingStarted => _onRpcProcessingStarted;

        readonly CallHandlers _callHandlers;
        readonly RpcPacker _rpcPacker;
        readonly IClient _client;
        readonly EventWithException<Action<IOperation, uint>> _onRpcProcessingStarted;

        public RawRpcSender(CallHandlers callHandlers, RpcPacker rpcPacker, IClient client)
        {
            var onRpcProcessingStarted = new EventWithException<Action<IOperation, uint>>(null);

            _callHandlers = callHandlers;
            _rpcPacker = rpcPacker;
            _client = client;
            _onRpcProcessingStarted = onRpcProcessingStarted;
        }

        public IOperation Rpc(uint methodNameHash, params object[] args)
        {
            int callId = _callHandlers.Create(methodNameHash, args, out CallHandler callHandler);
            byte[] packedRpc = _rpcPacker.PackMethod(methodNameHash, withResult: false, args);

            SendInternal(MessageType.Rpc, callId, packedRpc);

            _onRpcProcessingStarted.Fire(action => action(callHandler.operation, methodNameHash));

            return callHandler.operation;
        }

        public IOperation<TResult> Rpc<TResult>(uint methodNameHash, params object[] args)
        {
            int callId = _callHandlers.Create(methodNameHash, args, out CallHandler<TResult> callHandler);
            byte[] packedRpc = _rpcPacker.PackMethod(methodNameHash, withResult: true, args);

            SendInternal(MessageType.Rpc, callId, packedRpc);

            _onRpcProcessingStarted.Fire(action => action(callHandler.operation, methodNameHash));

            return callHandler.operation;
        }

        public void UnreliableRpc(uint methodNameHash, params object[] args)
        {
            byte[] packedRpc = _rpcPacker.PackMethod(methodNameHash, withResult: false, args);

            SendUnreliableInternal(packedRpc);
        }

        public IOperation SuccessResult(int callId, object result)
        {
            ResultHandler resultAckHandler = _callHandlers.CreateResultHandler(callId);

            SendInternal(
                MessageType.Result,
                callId,
                _rpcPacker.PackResult(
                    new InternalRpcResult
                    {
                        result = result
                    }
                )
            );

            return resultAckHandler.operation;
        }

        public IOperation ErrorResult(int callId, BaseProtocolException exception)
        {
            ResultHandler resultAckHandler = _callHandlers.CreateResultHandler(callId);

            SendInternal(
                MessageType.Result,
                callId,
                _rpcPacker.PackResult(
                    new InternalRpcResult
                    {
                        exception = exception
                    }
                )
            );

            return resultAckHandler.operation;
        }

        public void ResultAck(int callId)
        {
            SendInternal(MessageType.ResultAck, callId, Array.Empty<byte>());
        }

        public IOperation[] SendBatch((uint methodNameHash, object[] args)[] rpcs)
        {
            SendCode(MessageType.BeginBatch);

            IOperation[] operations = rpcs
               .Select(rpc => Rpc(rpc.methodNameHash, rpc.args))
               .ToArray();

            SendCode(MessageType.EndBatch);

            return operations;
        }

        void SendCode(MessageType messageType)
        {
            byte[] messageTypeBytes =
            {
                (byte)messageType
            };

            _client.Send(messageTypeBytes);
        }

        void SendInternal(MessageType messageType, int messageId, byte[] data)
        {
            byte[] messageTypeBytes =
            {
                (byte)messageType
            };

            byte[] asyncMessageIdBytes = BitConverter.GetBytes(messageId);
            byte[] messageWithHeader = BytesHelpers.Unite(messageTypeBytes, asyncMessageIdBytes, data);

            _client.Send(messageWithHeader);
        }

        void SendUnreliableInternal(byte[] data)
        {
            byte[] messageTypeBytes =
            {
                (byte)MessageType.UnreliableRpc
            };

            byte[] messageWithHeader = BytesHelpers.Unite(messageTypeBytes, data);

            _client.SendUnreliably(messageWithHeader);
        }
    }
}
