using Player.PlayerTransaction;
using PlayerProtocols.Player.Messenger;

namespace Player.Messenger.Interface
{
    class Triggers
    {
        readonly IClient.ISender _clientRpcSender;

        public Triggers(Logic.Logic logic, IClient.ISender clientRpcSender)
        {
            _clientRpcSender = clientRpcSender;

            logic.onMessageProcessed += OnMessageProcessed;
        }

        void OnMessageProcessed(string message, IPlayerTransaction.IDiff playerTransactionDiff)
        {
            _clientRpcSender.AddMessage(playerTransactionDiff.rpcs.batch, message);
        }
    }
}
