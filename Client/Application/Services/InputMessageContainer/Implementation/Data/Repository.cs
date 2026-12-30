using System.Collections.Generic;

namespace Client.Services.InputMessageContainer.Data
{
    class Repository
    {
        public bool hasMessage => _queue.Count > 0;

        readonly Queue<string> _queue;

        public Repository()
        {
            _queue = new Queue<string>();
        }

        public void PushMessage(string message)
        {
            _queue.Enqueue(message);
        }

        public string PopMessage()
        {
            return _queue.Dequeue();
        }
    }
}
