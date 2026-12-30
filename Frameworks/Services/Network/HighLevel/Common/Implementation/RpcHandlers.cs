using System.Collections.Generic;
using Network.Common.DataTypes;

namespace Network.Common
{
    class RpcHandlers : IHandlers
    {
        readonly Dictionary<uint, IRpcHandler> _rpcHandlersMap;
        readonly Dictionary<uint, IRpcHandler> _forbiddenRpcHandlersMap;

        public RpcHandlers()
        {
            _rpcHandlersMap = new Dictionary<uint, IRpcHandler>();
            _forbiddenRpcHandlersMap = new Dictionary<uint, IRpcHandler>();
        }

        public IRpcHandler Get(uint methodNameHash)
        {
            if (_forbiddenRpcHandlersMap.TryGetValue(methodNameHash, out IRpcHandler rpcHandler))
            {
                throw new MethodForbiddenException(methodNameHash);
            }

            if (!_rpcHandlersMap.TryGetValue(methodNameHash, out rpcHandler))
            {
                throw new MethodNotFoundException(methodNameHash);
            }

            return rpcHandler;
        }

        public void Add(IRpcHandler rpcHandler, bool forbidden = false)
        {
            foreach (uint methodHash in rpcHandler.methodHashes)
            {
                if (!forbidden)
                {
                    _rpcHandlersMap.Add(methodHash, rpcHandler);
                }
                else
                {
                    _forbiddenRpcHandlersMap.Add(methodHash, rpcHandler);
                }
            }
        }

        public void Remove(IRpcHandler rpcHandler)
        {
            foreach (uint methodHash in rpcHandler.methodHashes)
            {
                _rpcHandlersMap.Remove(methodHash);
                _forbiddenRpcHandlersMap.Remove(methodHash);
            }
        }

        public void Clear()
        {
            _rpcHandlersMap.Clear();
            _forbiddenRpcHandlersMap.Clear();
        }
    }
}
