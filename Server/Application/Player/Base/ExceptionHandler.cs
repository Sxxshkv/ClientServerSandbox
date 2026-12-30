using System;
using System.Collections;
using System.Collections.Generic;
using Monitoring.Log;
using Network.Common.DataTypes;
using Services.Processes;

namespace Player
{
    public class ExceptionHandler : IDefaultExceptionHandler
    {
        public event Action<Exception> onException;

        readonly ILogger _logger;
        readonly Dictionary<string, object> _logDetails;

        public ExceptionHandler(ILogger logger)
        {
            _logger = logger;
            _logDetails = new Dictionary<string, object>();
        }

        public void OnException(Exception exception)
        {
            try
            {
                LogData logData = exception is UnexpectedException unexpectedException
                    ? UnpackUnexpectedException(unexpectedException)
                    : new LogData(exception);

                logData.SetTags("Application", "Player");

                if (_logDetails != null)
                {
                    foreach (KeyValuePair<string, object> logDetail in _logDetails)
                    {
                        logData.AddDetailsPair(logDetail.Key, logDetail.Value);
                    }
                }

                _logger.Log(Severity.Error, logData);
            }
            catch (Exception handlingException)
            {
                LogExceptionWhileHandlingException(exception, handlingException);
            }
            finally
            {
                try
                {
                    onException?.Invoke(exception);
                }
                catch (Exception disconnectingException)
                {
                    LogExceptionWhileHandlingException(exception, disconnectingException);
                }
            }
        }

        public void AddDetailsPair(string key, object value)
        {
            _logDetails.Add(key, value);
        }

        void LogExceptionWhileHandlingException(Exception originalException, Exception handlingException)
        {
            _logger.Log(
                Severity.Error,
                new LogData(handlingException)
                   .AddDetailsPair("OriginalPlayerException", originalException.Message)
                   .SetTags("Application", "Player")
            );
        }

        LogData UnpackUnexpectedException(UnexpectedException exception)
        {
            var logData = new LogData(exception.Message);

            foreach (DictionaryEntry dictionaryEntry in exception.Data)
            {
                string key = $"Local_Details_{dictionaryEntry.Key}";

                logData.AddDetailsPair(key, dictionaryEntry.Value);
            }

            return logData;
        }
    }
}
