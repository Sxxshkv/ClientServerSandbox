using System;
using System.Threading;
using System.Threading.Tasks;
using Monitoring.Log;
using Utilities.Events;

namespace Services.Clock
{
    public class Clock : IClock
    {
        public IEventWithException<Action> onTick => _onTick;

        readonly EventWithException<Action> _onTick;
        readonly ILogger _logger;

        public Clock()
        {
            _onTick = new EventWithException<Action>(HandleExceptionInternal);
        }

        public async Task GetTask(int tickRate)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1d / tickRate));

            while (true)
            {
                _onTick.Fire(action => action());

                await timer.WaitForNextTickAsync();
            }
        }

        void HandleExceptionInternal(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception).SetTags("Application clock tick"));
        }
    }
}
