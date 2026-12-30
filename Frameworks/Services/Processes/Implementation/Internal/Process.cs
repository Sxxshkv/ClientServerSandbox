using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Services.Processes.Internal
{
    class Process : IEnumerator
    {
        public event Action onFinished;

        public ProcessState state => _state;
        public ProcessFinishReason finishReason => _finishReason;
        public Exception exception => _exception;
        public IEnumerable<IEnumerator> enumeratorsStack => _enumerators;

        public object Current => null;

        readonly Func<IEnumerator> _processFunc;
        readonly Stack<IEnumerator> _enumerators;
        readonly StackTrace _startStackTrace;
        ProcessState _state;
        ProcessFinishReason _finishReason;
        bool _interruptRequested;
        Exception _exception;
        bool _insideMoveNext;

        public Process(Func<IEnumerator> enumeratorFunc)
        {
            _startStackTrace = new StackTrace(skipFrames: 2, fNeedFileInfo: true);

            _state = ProcessState.WaitUntilStarted;
            _finishReason = ProcessFinishReason.Undefined;
            _interruptRequested = false;

            IEnumerator enumerator = enumeratorFunc();

            _enumerators = new Stack<IEnumerator>();
            _enumerators.Push(enumerator);
        }

        public bool MoveNext()
        {
            switch (_state)
            {
                case ProcessState.WaitUntilStarted:
                    _state = ProcessState.Started;
                    break;

                case ProcessState.Finished:
                    return false;
            }

            var currentFinishReason = ProcessFinishReason.Undefined;

            try
            {
                while (_enumerators.Count > 0)
                {
                    IEnumerator enumerator = _enumerators.Peek();

                    if (_interruptRequested)
                    {
                        currentFinishReason = ProcessFinishReason.Interrupted;
                        break;
                    }

                    bool moveNext;

                    try
                    {
                        _insideMoveNext = true;

                        moveNext = enumerator.MoveNext();
                    }
                    finally
                    {
                        _insideMoveNext = false;
                    }

                    if (_interruptRequested)
                    {
                        currentFinishReason = ProcessFinishReason.Interrupted;
                        break;
                    }

                    if (moveNext)
                    {
                        object current = enumerator.Current;

                        switch (current)
                        {
                            case null:
                                return true;

                            // When you call a method of type IEnumerable to a yield iterator
                            // instead of IEnumerator (which is easy to miss), an object is created
                            // that implements both IEnumerable and IEnumerator. If the method's return
                            // type is IEnumerable, MoveNext cannot be called (because _state = -2) and
                            // will return false.
                            // The code inside the method will not be executed.
                            // IEnumerator use only!
                            case IEnumerable _:
                                throw new Exception("Perhaps you are trying to use IEnumerable instead of IEnumerator");

                            case IEnumerator nestedEnumerator:
                                _enumerators.Push(nestedEnumerator);
                                break;

                            default:
                                throw new Exception("Unhandled return type in Enumerator")
                                {
                                    Data =
                                    {
                                        {
                                            "ReturnType", current.GetType()
                                               .Name
                                        }
                                    }
                                };
                        }
                    }
                    else
                    {
                        _enumerators.Pop();
                    }
                }
            }
            catch (Exception exception)
            {
                string enumeratorsStack = string.Join("\n", _enumerators);
                exception.AppendStackTrace($"{enumeratorsStack}\n{_startStackTrace}");

                currentFinishReason = ProcessFinishReason.Exception;
                _exception = exception;
            }

            Finish(currentFinishReason);

            return false;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }

        public void Interrupt()
        {
            switch (_state)
            {
                case ProcessState.WaitUntilStarted:
                    SetFinished(ProcessFinishReason.Interrupted);
                    break;

                case ProcessState.Started:
                    _interruptRequested = true;

                    if (!_insideMoveNext)
                    {
                        Finish(ProcessFinishReason.Interrupted);
                    }

                    break;
            }
        }

        void Finish(ProcessFinishReason currentFinishReason)
        {
            // This guarantees calling 'finally' block for enumerator in case of exception at any nesting level.
            // Source: http://www.plainionist.net/Enumerator-Dispose-YieldReturn/
            foreach (IEnumerator enumerator in _enumerators)
            {
                var disposable = enumerator as IDisposable;
                disposable?.Dispose();
            }

            _enumerators.Clear();

            switch (currentFinishReason)
            {
                case ProcessFinishReason.Undefined:
                    currentFinishReason = ProcessFinishReason.Succeeded;
                    break;
            }

            SetFinished(currentFinishReason);
        }

        void SetFinished(ProcessFinishReason currentFinishReason)
        {
            _state = ProcessState.Finished;
            _finishReason = currentFinishReason;

            onFinished?.Invoke();
        }
    }
}
