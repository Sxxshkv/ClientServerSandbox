using System.Collections;
using Network.Common;

namespace Player.PlayerTransaction
{
    public interface IPlayerTransaction
    {
        public interface IDiff
        {
            interface IRpcs
            {
                RpcBatch batch { get; }
            }

            IRpcs rpcs { get; }
        }

        IDiff diff { get; }
        IEnumerator Commit();
    }
}
