using System;
using Utilities.Operation;

namespace Network.Common.Calls
{
    class CallHandler : BaseCallHandler
    {
        public IOperation operation => _operation;

        readonly Operation _operation;

        public CallHandler(TimeSpan timestamp, object[] args, uint methodHash)
            : base(timestamp, methodHash, args)
        {
            _operation = new Operation();
        }

        public override void SetResult(object result)
        {
            if (result is not true)
            {
                throw new Exception("Unexpected result in void call");
            }

            _operation.SetFinished();
        }

        public override void SetException(Exception exception)
        {
            _operation.SetException(exception);
        }
    }

    class CallHandler<TResult> : BaseCallHandler
    {
        public IOperation<TResult> operation => _operation;

        readonly Operation<TResult> _operation;

        public CallHandler(TimeSpan timestamp, object[] args, uint methodHash)
            : base(timestamp, methodHash, args)
        {
            _operation = new Operation<TResult>();
        }

        public override void SetResult(object result)
        {
            _operation.SetResult((TResult)result);
        }

        public override void SetException(Exception exception)
        {
            _operation.SetException(exception);
        }
    }
}
