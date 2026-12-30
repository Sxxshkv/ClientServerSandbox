using System;
using System.Linq;
using Network.Common;
using Player.PlayerTransaction;

namespace Player.Messenger.Logic
{
    class Logic
    {
        public event Action<string, IPlayerTransaction.IDiff> onMessageProcessed;

        readonly IRpcConnection _rpcConnection;

        public void ProcessMessage(string message, IPlayerTransaction.IDiff playerTransactionDiff)
        {
            string processedMessage = new(
                message
                   .Reverse()
                   .ToArray()
            );

            onMessageProcessed?.Invoke(processedMessage, playerTransactionDiff);
        }
    }
}
