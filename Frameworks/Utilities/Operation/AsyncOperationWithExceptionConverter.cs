using System;

namespace Utilities.Operation
{
    public class OperationWithExceptionConverter : IOperation
    {
        public bool isFinished => _operation.isFinished;
        public bool isFailed => _operation.isFailed;
        public Exception exception => _exceptionConverter.Invoke(_operation.exception);

        readonly IOperation _operation;
        readonly Func<Exception, Exception> _exceptionConverter;

        public OperationWithExceptionConverter(IOperation operation, Func<Exception, Exception> exceptionConverter)
        {
            _operation = operation;
            _exceptionConverter = exceptionConverter;
        }
    }

    public class OperationWithExceptionConverter<TResult> : IOperation<TResult>
    {
        public TResult result => _operation.result;
        public bool isFinished => _operation.isFinished;
        public bool isFailed => _operation.isFailed;
        public Exception exception => _exceptionConverter.Invoke(_operation.exception);

        readonly IOperation<TResult> _operation;
        readonly Func<Exception, Exception> _exceptionConverter;
        TResult _result;

        public OperationWithExceptionConverter(IOperation<TResult> operation,
            Func<Exception, Exception> exceptionConverter)
        {
            _operation = operation;
            _exceptionConverter = exceptionConverter;
        }
    }
}
