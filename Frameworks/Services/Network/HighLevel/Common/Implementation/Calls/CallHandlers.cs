using System;
using System.Collections.Generic;
using Network.Common.DataTypes;
using Services.Timer;
using Utilities.Extentions;

namespace Network.Common.Calls
{
    class CallHandlers
    {
        readonly Dictionary<int, BaseCallHandler> _callHandlers;
        readonly Dictionary<int, ResultHandler> _resultHandlers;
        readonly ITimer _timer;
        readonly TimeSpan _expirationTime;
        readonly IdGenerator _idGenerator;

        public CallHandlers(ITimer timer, TimeSpan expirationTime)
        {
            var callHandlers = new Dictionary<int, BaseCallHandler>();
            var resultHandlers = new Dictionary<int, ResultHandler>();
            var idGenerator = new IdGenerator();

            _timer = timer;
            _expirationTime = expirationTime;
            _idGenerator = idGenerator;
            _callHandlers = callHandlers;
            _resultHandlers = resultHandlers;
        }

        public int Create(uint methodHash, object[] args, out CallHandler callHandler)
        {
            callHandler = new CallHandler(_timer.timestamp, args, methodHash);

            return CreateInternal(callHandler);
        }

        public ResultHandler CreateResultHandler(int callId)
        {
            var resultHandler = new ResultHandler(_timer.timestamp);

            _resultHandlers.Add(callId, resultHandler);

            return resultHandler;
        }

        public int Create<TResult>(uint methodHash, object[] args, out CallHandler<TResult> callHandler)
        {
            callHandler = new CallHandler<TResult>(_timer.timestamp, args, methodHash);

            return CreateInternal(callHandler);
        }

        int CreateInternal(BaseCallHandler callHandler)
        {
            int callId = _idGenerator.Next();

            _callHandlers.Add(callId, callHandler);

            return callId;
        }

        public void SetResult(int callId, object result)
        {
            _callHandlers[callId]
               .SetResult(result);

            _callHandlers.Remove(callId);
        }

        public void SetException(int callId, Exception exception)
        {
            _callHandlers[callId]
               .SetException(exception);

            _callHandlers.Remove(callId);
        }

        public void SetResultAcked(int callId)
        {
            _resultHandlers[callId]
               .SetAcknowledged();

            _resultHandlers.Remove(callId);
        }

        public void RefreshExpiration()
        {
            IReadOnlyCollection<KeyValuePair<int, BaseCallHandler>> expiredCallHandlers =
                _callHandlers.RemoveAll(kv => IsExpired(kv.Value.timestamp));

            if (expiredCallHandlers != null)
            {
                foreach ((int _, BaseCallHandler callHandler) in expiredCallHandlers)
                {
                    callHandler.SetException(new RpcResultTimeoutException(callHandler.methodHash));
                }
            }

            IReadOnlyCollection<KeyValuePair<int, ResultHandler>> expiredResultHandlers =
                _resultHandlers.RemoveAll(kv => IsExpired(kv.Value.timestamp));

            if (expiredResultHandlers != null)
            {
                foreach ((int _, ResultHandler resultHandler) in expiredResultHandlers)
                {
                    resultHandler.SetException(new RpcResultAckTimeoutException());
                }
            }
        }

        bool IsExpired(TimeSpan handlerCreationTimestamp)
        {
            return _timer.timestamp >= handlerCreationTimestamp + _expirationTime;
        }

        public void Clear()
        {
            foreach ((int _, BaseCallHandler callHandler) in _callHandlers)
            {
                callHandler.SetException(new RpcInterruptedException(callHandler.methodHash));
            }

            foreach ((int _, ResultHandler resultHandler) in _resultHandlers)
            {
                resultHandler.SetException(new RpcResultAckInterruptedException());
            }

            _callHandlers.Clear();
            _resultHandlers.Clear();
        }

        public bool ContainsCallHandler(int callId)
        {
            return _callHandlers.ContainsKey(callId);
        }

        public bool ContainsResultHandler(int callId)
        {
            return _resultHandlers.ContainsKey(callId);
        }

        public uint GetMethodHash(int callId)
        {
            return _callHandlers[callId].methodHash;
        }

        public object[] GetArgs(int callId)
        {
            return _callHandlers[callId].args;
        }
    }
}
