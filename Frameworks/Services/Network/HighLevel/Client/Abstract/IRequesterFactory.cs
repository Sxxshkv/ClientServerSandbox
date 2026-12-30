using Network.Common.Protocol.Request;

namespace Services.Network.Client
{
    public interface IRequesterFactory
    {
        TCallerProtocol GetRequester<TCallerProtocol>(RequestConfiguration requestConfiguration)
            where TCallerProtocol : IRpcRequestCaller;
    }
}
