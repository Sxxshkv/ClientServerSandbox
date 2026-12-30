using Utilities.Operation;

namespace Client.Player.Messenger
{
    public interface IController
    {
        string PopMessage();
        IOperation SendMessage(string message);
    }
}
