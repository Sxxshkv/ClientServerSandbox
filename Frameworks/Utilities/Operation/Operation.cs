namespace Utilities.Operation
{
    public class Operation : OperationBase
    {
        public void SetFinished()
        {
            SetFinishedInternal();
        }
    }

    public class Operation<TResult>
        : OperationBase,
          IOperation<TResult>
    {
        public TResult result => _result;

        TResult _result;

        public void SetResult(TResult result)
        {
            SetFinishedInternal();

            _result = result;
        }
    }
}
