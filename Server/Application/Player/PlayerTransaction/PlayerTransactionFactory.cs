using Network.Common;

namespace Player.PlayerTransaction
{
    public class PlayerTransactionsFactory : IPlayerTransactionsFactory
    {
        readonly IRpcConnection _rpcConnection;

        public PlayerTransactionsFactory(IRpcConnection rpcConnection)
        {
            _rpcConnection = rpcConnection;
        }

        public IPlayerTransaction Create()
        {
            return new PlayerTransaction(_rpcConnection, ignoreSendRpcs: false);
        }
    }
}
