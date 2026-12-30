using System;
using System.Collections;
using System.Collections.Generic;
using Services.Processes.Internal;

namespace Services.Processes
{
    public class SerialProcessor
        : IProcessor,
          IProcessorForHandler
    {
        class ProcessInfo
        {
            public Process process;
            public Action<Exception> onException;
        }

        public int queueCount => _processes.Count;

        readonly IProcessorDriver _processorDriver;
        readonly IDefaultExceptionHandler _defaultExceptionHandler;
        readonly List<ProcessInfo> _processes;
        Process _currentProcess;
        bool _isDestroyed;
        bool _queueDispatchingPaused;
        bool _dispatchQueueProcessRunning;

        public SerialProcessor(IProcessorDriver processorDriver,
            IDefaultExceptionHandler defaultExceptionHandler = null)
        {
            _processorDriver = processorDriver;
            _defaultExceptionHandler = defaultExceptionHandler;
            _processes = new List<ProcessInfo>();
        }

        public IProcessHandler StartProcess(Func<IEnumerator> enumeratorFunc, Action<Exception> onException = null)
        {
            AssertDestroyed();

            var process = new Process(enumeratorFunc);
            var processHandler = new ProcessHandler(process, this);

            _processes.Add(
                new ProcessInfo
                {
                    process = process,
                    onException = onException
                }
            );

            if (!_dispatchQueueProcessRunning)
            {
                _processorDriver.Execute(DispatchQueue());
            }

            return processHandler;
        }

        void IProcessorForHandler.InterruptProcess(Process process)
        {
            process.Interrupt();

            int index = _processes.FindIndex(pi => pi.process == process);

            if (index != -1)
            {
                _processes.RemoveAt(index);
            }
        }

        public void SetQueueDispatchingPaused(bool isPaused)
        {
            if (isPaused == _queueDispatchingPaused)
            {
                throw new Exception("Attempt to change paused state to the same")
                {
                    Data =
                    {
                        { "Value", isPaused }
                    }
                };
            }

            _queueDispatchingPaused = isPaused;
        }

        public void Destroy()
        {
            AssertDestroyed();

            InterruptAllProcesses();

            _isDestroyed = true;
        }

        public void InterruptAllProcesses()
        {
            AssertDestroyed();

            _currentProcess?.Interrupt();

            InterruptPendingProcesses();
        }

        public void InterruptPendingProcesses()
        {
            foreach (ProcessInfo processInfo in _processes.ToArray())
            {
                processInfo.process.Interrupt();
            }

            _processes.Clear();
        }

        public bool TryGetCurrent(out IProcessHandler processHandler)
        {
            processHandler = _currentProcess != null
                ? new ProcessHandler(_currentProcess, this)
                : null;

            return processHandler != null;
        }

        void AssertDestroyed()
        {
            if (_isDestroyed)
            {
                throw new Exception("Attempt to use destroyed processor");
            }
        }

        IEnumerator DispatchQueue()
        {
            _dispatchQueueProcessRunning = true;

            while (_queueDispatchingPaused)
            {
                yield return null;
            }

            while (_processes.Count > 0)
            {
                ProcessInfo processInfo = _processes[0];
                _processes.RemoveAt(0);

                _currentProcess = processInfo.process;
                processInfo.process.onFinished += () => OnFinished(processInfo);

                while (processInfo.process.MoveNext())
                {
                    yield return null;
                }

                while (_queueDispatchingPaused)
                {
                    yield return null;
                }
            }

            _currentProcess = null;
            _dispatchQueueProcessRunning = false;
        }

        void OnFinished(ProcessInfo processInfo)
        {
            if (processInfo.process.exception != null)
            {
                if (processInfo.onException != null)
                {
                    try
                    {
                        processInfo.onException.Invoke(_currentProcess.exception);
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
                    _defaultExceptionHandler?.OnException(_currentProcess.exception);
                }
            }
        }
    }
}
