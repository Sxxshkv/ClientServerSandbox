using System.Collections;
using Network.Common;
using Player.PlayerTransaction;
using PlayerProtocols.Player.Messenger;
using Services.DI;

namespace Player.Messenger.Interface
{
    class ClientRpcHandler
        : BaseRpcHandler<IServer>,
          IServer.IReceiver
    {
        readonly Logic.Logic _logic;
        readonly IPlayerTransactionsFactory _playerTransactionsFactory;

        public ClientRpcHandler(IContainer playerDiContainer, Logic.Logic logic)
            : base(playerDiContainer.Resolve<PlayerSerialProcessor>())
        {
            _logic = logic;
            _playerTransactionsFactory = playerDiContainer.Resolve<IPlayerTransactionsFactory>();
        }

        public IEnumerator ProcessMessage(string message)
        {
            IPlayerTransaction playerTransaction = _playerTransactionsFactory.Create();

            _logic.ProcessMessage(message, playerTransaction.diff);

            yield return playerTransaction.Commit();
        }
    }
}
