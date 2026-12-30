using System;
using System.Collections;
using System.Collections.Generic;
using Services.Processes.Internal;

namespace Services.Processes
{
    public class ParallelProcessor
        : IProcessor,
          IProcessorForHandler
    {
        readonly IProcessorDriver _processorDriver;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly List<Process> _processes;
        bool _isDestroyed;

        public ParallelProcessor(IProcessorDriver processorDriver,
            IDefaultExceptionHandler defaultExceptionHandler = null)
        {
            _processorDriver = processorDriver;
            _defaultExceptionHandler = defaultExceptionHandler;
            _processes = new List<Process>();
        }

        public IProcessHandler StartProcess(Func<IEnumerator> enumeratorFunc, Action<Exception> onException = null)
        {
            AssertDestroyed();

            var process = new Process(enumeratorFunc);

            _processes.Add(process);

            process.onFinished += () => OnFinished(process, onException);

            var processHandler = new ProcessHandler(process, this);

            _processorDriver.Execute(process);

            return processHandler;
        }

        void IProcessorForHandler.InterruptProcess(Process process)
        {
            process.Interrupt();
        }

        public void Destroy()
        {
            AssertDestroyed();

            InterruptAllProcesses();

            _processes.Clear();
            _isDestroyed = true;
        }

        public void InterruptAllProcesses()
        {
            AssertDestroyed();

            foreach (Process process in _processes.ToArray())
            {
                process.Interrupt();
            }
        }

        void OnFinished(Process process, Action<Exception> onException)
        {
            _processes.Remove(process);

            if (process.exception != null)
            {
                if (onException != null)
                {
                    try
                    {
                        onException.Invoke(process.exception);
                    }
                    catch (Exception exception)
                    {
                        if (_defaultExceptionHandler != null)
                        {
                            _defaultExceptionHandler.OnException(exception);
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
                else
                {
                    _defaultExceptionHandler?.OnException(process.exception);
                }
            }
        }

        void AssertDestroyed()
        {
            if (_isDestroyed)
            {
                throw new Exception("Attempt to use destroyed processor");
            }
        }
    }
}
