namespace Network.Common
{
    public interface IRpcProtocol { }

    public interface IRpcProtocol<TSender, TReceiver> : IRpcProtocol
        where TSender : IRpcSender
        where TReceiver : IRpcReceiver { }
}
