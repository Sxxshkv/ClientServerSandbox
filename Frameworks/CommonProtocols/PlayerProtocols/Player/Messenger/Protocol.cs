using System.Collections;
using Network.Common;
using Utilities.Operation;

namespace PlayerProtocols.Player.Messenger
{
    public class ServerContext
    {
        public string[] initialMessages;
    }

    public interface IClient : IRpcProtocol<IClient.ISender, IClient.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            void AddMessage(string message);
        }

        public interface ISender : IRpcSender
        {
            void AddMessage(RpcBatch batch, string message);
        }
    }

    public interface IServer : IRpcProtocol<IServer.ISender, IServer.IReceiver>
    {
        public interface IReceiver : IRpcReceiver
        {
            IEnumerator ProcessMessage(string message);
        }

        public interface ISender : IRpcSender
        {
            IOperation ProcessMessage(string message);
        }
    }
}
