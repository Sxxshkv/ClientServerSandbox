using System;

namespace Monitoring.Log
{
    public class ConsoleLogger : ILogger
    {
        public void Log(Severity severity, LogData logData)
        {
            while (logData != null)
            {
                LogInternal(severity, logData);
                logData = logData.inner;
            }
        }

        void LogInternal(Severity severity, LogData logData)
        {
            switch (severity)
            {
                case Severity.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;

                case Severity.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }

            Console.WriteLine(LogFormatter.FormatLogData(logData, needTime: true));

            Console.ResetColor();
        }
    }
}
