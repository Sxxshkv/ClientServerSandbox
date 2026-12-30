using Network.Common;

namespace Player.PlayerTransaction
{
    class Diff : IPlayerTransaction.IDiff
    {
        public IPlayerTransaction.IDiff.IRpcs rpcs => _rpcs;
        public IRpcsCommitter rpcsCommitter => _rpcs;

        readonly Rpcs _rpcs;

        public Diff(IRpcConnection connection, bool ignoreSendRpcs)

        {
            _rpcs = new Rpcs(connection, ignoreSendRpcs);
        }
    }
}
