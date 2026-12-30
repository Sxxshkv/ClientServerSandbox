using Utilities.Operation;

namespace Network.Common
{
    public interface IRawRpcSender
    {
        IOperation Rpc(uint methodNameHash, params object[] args);
        IOperation<TResult> Rpc<TResult>(uint methodNameHash, params object[] args);
        void UnreliableRpc(uint methodNameHash, params object[] args);
        IOperation SuccessResult(int callId, object result);
        IOperation ErrorResult(int callId, BaseProtocolException exception);
    }
}
