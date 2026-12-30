namespace Network.Common
{
    public interface IRpcConnectionProtocol { }

    public interface IRpcConnectionProtocol<TInitiator, TAcceptor> : IRpcConnectionProtocol
        where TInitiator : IRpcConnectionInitiator
        where TAcceptor : IRpcConnectionAcceptor { }
}
