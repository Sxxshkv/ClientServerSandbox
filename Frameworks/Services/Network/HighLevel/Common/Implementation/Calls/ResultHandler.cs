using System;
using Utilities.Operation;

namespace Network.Common.Calls
{
    class ResultHandler
    {
        public IOperation operation => _operation;
        public TimeSpan timestamp => _timestamp;

        readonly TimeSpan _timestamp;
        readonly Operation _operation;

        public ResultHandler(TimeSpan timestamp)
        {
            _timestamp = timestamp;
            _operation = new Operation();
        }

        public void SetAcknowledged()
        {
            _operation.SetFinished();
        }

        public void SetException(Exception exception)
        {
            _operation.SetException(exception);
        }
    }
}
