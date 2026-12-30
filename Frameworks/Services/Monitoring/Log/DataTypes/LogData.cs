using System;
using System.Collections;
using System.Collections.Generic;
using Utilities.Extentions;

namespace Monitoring.Log
{
    public class LogData
    {
        public string message => _message;
        public Dictionary<string, object> details => _details;
        public string stackTrace => _stackTrace;
        public DateTime utc => _utc;
        public string[] tags => _tags;
        public LogData inner => _inner;
        public string nestingId => _nestingId;
        public int nestingIndex => _nestingIndex;

        readonly DateTime _utc;
        readonly LogData _inner;
        readonly string _message;
        readonly string _stackTrace;
        readonly Dictionary<string, object> _details;
        readonly string _nestingId;
        readonly int _nestingIndex;
        string _context;
        string[] _tags;

        public LogData(string message)
        {
            _utc = DateTime.UtcNow;
            _message = message;
            _details = new Dictionary<string, object>();
        }

        public LogData(Exception exception, string messageOverride = null)
            : this(
                exception,
                exception.InnerException != null
                    ? Guid.Guid.Generate()
                    : null,
                nestingIndex: 0,
                messageOverride
            ) { }

        LogData(Exception exception, string nestingId, int nestingIndex, string messageOverride)
            : this(messageOverride ?? exception.GetMessageOrType())
        {
            _stackTrace = exception.StackTrace;
            _nestingId = nestingId;
            _nestingIndex = nestingIndex;

            foreach (DictionaryEntry kv in exception.Data)
            {
                _details[kv.Key.ToString()] = kv.Value;
            }

            if (exception.InnerException != null)
            {
                _inner = new LogData(exception.InnerException, nestingId, nestingIndex + 1, messageOverride: null);
            }
        }

        public LogData AddDetailsPair(string key, object value)
        {
            _details[key] = value;

            return this;
        }

        public LogData SetTags(params string[] errorTags)
        {
            _tags = errorTags;

            return this;
        }
    }
}
