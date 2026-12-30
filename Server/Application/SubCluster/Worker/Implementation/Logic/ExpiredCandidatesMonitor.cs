using System;
using System.Collections;
using System.Collections.Generic;
using Monitoring.Log;
using Services.Processes;
using Services.Timer;
using Utilities.Extentions;
using Utilities.Operation;
using Utilities.Operation.Extensions;

namespace SubCluster.Worker.Logic
{
    class ExpiredCandidatesMonitor<TConsumerData>
        where TConsumerData : IConsumerData
    {
        static readonly TimeSpan Period = TimeSpan.FromMinutes(1);

        readonly Data.CandidatesRepository<TConsumerData> _candidatesRepository;
        readonly ITimer _timer;
        readonly ParallelProcessor _parallelProcessor;
        readonly IMasterNotifier _masterNotifier;
        readonly ILogger _logger;

        public ExpiredCandidatesMonitor(Data.CandidatesRepository<TConsumerData> candidatesRepository, ITimer timer,
            ParallelProcessor parallelProcessor, IMasterNotifier masterNotifier, ILogger logger)
        {
            _candidatesRepository = candidatesRepository;
            _timer = timer;
            _parallelProcessor = parallelProcessor;
            _masterNotifier = masterNotifier;
            _logger = logger;

            StartMonitor(TimeSpan.Zero);
        }

        void StartMonitor(TimeSpan initialDelay)
        {
            _parallelProcessor.StartProcess(
                () => Process(initialDelay),
                exception =>
                {
                    _logger.Log(Severity.Error, new LogData(exception));
                    StartMonitor(TimeSpan.FromSeconds(1));
                }
            );
        }

        IEnumerator Process(TimeSpan delay)
        {
            yield return _timer.Delay(delay);

            while (true)
            {
                TimeSpan now = _timer.timestamp;

                List<string> removedConsumerCandidates =
                    _candidatesRepository.RemoveAll(c => now >= c.expirationTimestamp);

                if (removedConsumerCandidates != null)
                {
                    _parallelProcessor.StartProcess(
                        () => NotifyMasterOnExpiredCandidates(removedConsumerCandidates.ToArray())
                    );
                }

                yield return _timer.Delay(Period);
            }
        }

        IEnumerator NotifyMasterOnExpiredCandidates(string[] sessionTokens)
        {
            IOperation asyncOperation = _masterNotifier.ConsumersRemoved(sessionTokens);

            yield return asyncOperation.WaitFinishedProcess();

            if (asyncOperation.isFailed)
            {
                asyncOperation.exception.Rethrow();
            }
        }
    }
}
