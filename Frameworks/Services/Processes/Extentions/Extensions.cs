using System;
using System.Collections;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace Services.Processes.Extensions
{
    public static class Extensions
    {
        public static IOperation<TResult> StartAsyncOperation<TResult>(this IProcessor processor,
            Func<AsyncResult<TResult>, IEnumerator> func)
        {
            var operation = new Operation<TResult>();

            processor.StartProcess(() => operation.AssignResultOf(func), operation.SetException);

            return operation;
        }

        public static IOperation StartAsyncOperation(this IProcessor processor, Func<IEnumerator> func)
        {
            var operation = new Operation();

            processor.StartProcess(() => operation.AssignResultOf(func), operation.SetException);

            return operation;
        }

        static IEnumerator AssignResultOf<T>(this Operation<T> operation, Func<AsyncResult<T>, IEnumerator> func)
        {
            var result = new AsyncResult<T>();

            yield return func(result);

            operation.SetResult(result.Get());
        }

        static IEnumerator AssignResultOf(this Operation operation, Func<IEnumerator> func)
        {
            yield return func();

            operation.SetFinished();
        }

        public static IEnumerator AwaitWithExceptionRethrow(this IOperation operation)
        {
            yield return operation.WaitFinishedProcess();

            if (operation.isFailed)
            {
                operation.exception.Rethrow();
            }
        }

        public static IEnumerator AwaitWithExceptionRethrow(this IOperation operation,
            Func<Exception, Exception> exceptionConverter)
        {
            yield return operation.WaitFinishedProcess();

            if (operation.isFailed)
            {
                exceptionConverter
                   .Invoke(operation.exception)
                   .Rethrow();
            }
        }

        public static IOperation<TOutResult> WithResultConverter<TInResult, TOutResult>(
            this IOperation<TInResult> operation, Func<TInResult, TOutResult> resultConverter)
        {
            return new OperationWithResultConverter<TInResult, TOutResult>(operation, resultConverter);
        }

        public static IOperation<TResult> WithExceptionConverter<TResult>(this IOperation<TResult> operation,
            Func<Exception, Exception> exceptionConverter)
        {
            return new OperationWithExceptionConverter<TResult>(operation, exceptionConverter);
        }

        public static IOperation WithExceptionConverter(this IOperation operation,
            Func<Exception, Exception> exceptionConverter)
        {
            return new OperationWithExceptionConverter(operation, exceptionConverter);
        }
    }
}
