using System;

namespace Utilities.Operation
{
    public class OperationWithResultConverter<TInResult, TOutResult> : IOperation<TOutResult>
    {
        public bool isFinished => _operation.isFinished;
        public bool isFailed => _operation.isFailed;
        public Exception exception => _operation.exception;
        public TOutResult result => _resultConverter.Invoke(_operation.result);

        readonly IOperation<TInResult> _operation;
        readonly Func<TInResult, TOutResult> _resultConverter;

        public OperationWithResultConverter(IOperation<TInResult> operation,
            Func<TInResult, TOutResult> resultConverter)
        {
            _operation = operation;
            _resultConverter = resultConverter;
        }
    }
}
