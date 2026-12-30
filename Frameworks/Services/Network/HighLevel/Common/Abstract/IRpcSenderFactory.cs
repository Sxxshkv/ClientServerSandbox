namespace Network.Common
{
    public interface IRpcSenderFactory
    {
        TSenderProtocol GetSender<TSenderProtocol>(IRawRpcSender rawRpcSender)
            where TSenderProtocol : IRpcSender;
    }
}
