using System;

namespace Utilities.Operation
{
    public interface IOperation
    {
        public bool isFinished { get; }
        public bool isFailed { get; }
        public Exception exception { get; }
    }

    public interface IOperation<out TResult> : IOperation
    {
        TResult result { get; }
    }
}
