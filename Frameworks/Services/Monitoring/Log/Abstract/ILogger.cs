namespace Monitoring.Log
{
    public interface ILogger
    {
        void Log(Severity severity, LogData logData);
    }

}
