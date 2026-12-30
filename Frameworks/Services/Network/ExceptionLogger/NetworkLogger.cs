using System;
using Monitoring.Log;

namespace Network.ExceptionLogger
{
    public class NetworkLogger : IExceptionLogger
    {
        readonly ILogger _logger;
        readonly string[] _exceptionTags;

        public NetworkLogger(ILogger logger, params string[] exceptionTags)
        {
            _exceptionTags = exceptionTags;
            _logger = logger;
        }

        public void Log(Exception exception)
        {
            _logger.Log(Severity.Error, new LogData(exception).SetTags(_exceptionTags));
        }
    }
}
