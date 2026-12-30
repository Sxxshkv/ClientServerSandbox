namespace Network.Common.Protocol.Request
{
    public interface IRpcRequestProtocol { }

    public interface IRpcRequestProtocol<TCaller, TExecutor> : IRpcRequestProtocol
        where TCaller : IRpcRequestCaller
        where TExecutor : IRpcRequestExecutor { }
}
