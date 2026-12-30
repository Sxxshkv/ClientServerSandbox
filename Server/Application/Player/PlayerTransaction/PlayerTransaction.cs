using System.Collections;
using Network.Common;

namespace Player.PlayerTransaction
{
    class PlayerTransaction : IPlayerTransaction
    {
        public IPlayerTransaction.IDiff diff => _diff;

        readonly Diff _diff;

        public PlayerTransaction(IRpcConnection rpcConnection, bool ignoreSendRpcs)
        {
            _diff = new Diff(rpcConnection, ignoreSendRpcs);
        }

        public IEnumerator Commit()
        {
            //TODO: yield return commit db diff

            if (_diff.rpcsCommitter.hasAny)
            {
                _diff.rpcsCommitter.Commit();
            }

            yield break;
        }
    }
}
