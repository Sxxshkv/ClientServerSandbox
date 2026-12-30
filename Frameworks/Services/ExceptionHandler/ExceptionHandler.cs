using System;
using Monitoring.Log;
using Services.Processes;
using INetworkExceptionHandlerAlias = Network.Common.IExceptionHandler;

namespace Services.ExceptionsHandling
{
    public class ExceptionHandler
        : IDefaultExceptionHandler,
          INetworkExceptionHandlerAlias,
          Services.ExceptionHandler.IExceptionHandler
    {
        readonly ILogger _logger;

        public ExceptionHandler(ILogger logger)
        {
            _logger = logger;
        }

        void IDefaultExceptionHandler.OnException(Exception exception)
        {
            HandleExceptionInternal(exception);
        }

        void Services.ExceptionHandler.IExceptionHandler.OnException(Exception exception)
        {
            HandleExceptionInternal(exception);
        }

        void INetworkExceptionHandlerAlias.OnException(Exception exception)
        {
            HandleExceptionInternal(exception);
        }

        void HandleExceptionInternal(Exception exception)
        {
            var logData = new LogData(exception);

            _logger.Log(Severity.Error, logData.SetTags("Application"));
        }
    }
}
