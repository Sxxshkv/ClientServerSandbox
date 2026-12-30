using System;
using System.Collections.Generic;
using System.Text;

namespace Monitoring.Log
{
    public static class LogFormatter
    {
        public static string FormatLogData(LogData logData, bool needTime)
        {
            var stringBuilder = new StringBuilder();

            if (needTime)
            {
                stringBuilder.Append($"[{logData.utc} utc] ");
            }

            while (true)
            {
                stringBuilder.Append($"{logData.message}");

                if (logData.details != null
                 && logData.details.Count > 0)
                {
                    stringBuilder.Append("\nData:");

                    foreach (KeyValuePair<string, object> kv in logData.details)
                    {
                        stringBuilder.Append($"\n{kv.Key} : {Serialize(kv.Value)}");
                    }
                }

                if (!string.IsNullOrEmpty(logData.stackTrace))
                {
                    stringBuilder.Append("\nStackTrace:\n");
                    stringBuilder.Append($"{logData.stackTrace}");
                }

                logData = logData.inner;

                if (logData == null)
                {
                    break;
                }

                stringBuilder.AppendLine();
            }

            return stringBuilder.ToString();
        }

        static string Serialize(object value)
        {
            switch (value)
            {
                case null:
                    return null;

                case string str:
                    return str;
            }

            Type objectType = value.GetType();

            if (objectType.IsPrimitive)
            {
                return value.ToString();
            }

            return value.ToString();
        }
    }
}
