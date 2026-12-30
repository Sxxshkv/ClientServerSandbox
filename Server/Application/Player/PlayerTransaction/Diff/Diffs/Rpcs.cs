using Network.Common;
using Network.Common.DataTypes;

namespace Player.PlayerTransaction
{
    interface IRpcsCommitter
    {
        bool hasAny { get; }
        void Commit();
    }

    class Rpcs
        : IPlayerTransaction.IDiff.IRpcs,
          IRpcsCommitter
    {
        public RpcBatch batch => _batch;
        public bool hasAny => !_batch.isEmpty;
        readonly IRpcConnection _connection;
        readonly bool _ignoreSend;
        readonly RpcBatch _batch;

        public Rpcs(IRpcConnection connection, bool ignoreSend)
        {
            _connection = connection;
            _ignoreSend = ignoreSend;
            _batch = new RpcBatch();
        }

        public void Commit()
        {
            if (!_ignoreSend
             && _connection.stateMachine.state != RpcConnectionState.Disconnected)
            {
                _connection.SendBatch(_batch);
            }
        }
    }
}
