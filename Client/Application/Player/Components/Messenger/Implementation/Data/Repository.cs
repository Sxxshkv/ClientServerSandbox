using System.Collections.Generic;

namespace Client.Player.Messenger.Data
{
    public class Repository
    {
        public bool hasMessage => _messagesQueue.Count > 0;

        readonly Queue<string> _messagesQueue;

        public Repository(string[] messages)
        {
            _messagesQueue = new Queue<string>(messages);
        }

        public void PushMessage(string message)
        {
            _messagesQueue.Enqueue(message);
        }

        public string PopMessage()
        {
            return _messagesQueue.Dequeue();
        }
    }
}
