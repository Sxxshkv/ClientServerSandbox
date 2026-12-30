using System;

namespace Utilities.Operation
{
    public abstract class OperationBase : IOperation
    {
        public bool isFinished => _isFinished;
        public bool isFailed => _isFailed;
        public Exception exception => _exception;

        bool _isFinished;
        bool _isFailed;
        Exception _exception;

        public void SetException(Exception exception)
        {
            SetFinishedInternal();

            _exception = exception;
            _isFailed = true;
        }

        protected void SetFinishedInternal()
        {
            if (_isFinished)
            {
                throw new Exception("Operation has already been finished");
            }

            _isFinished = true;
        }
    }
}
