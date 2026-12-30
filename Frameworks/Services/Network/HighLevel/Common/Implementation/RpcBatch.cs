using System;
using System.Collections.Generic;

namespace Network.Common
{
    public class RpcBatch
    {
        public bool isEmpty => _rpcs.Count == 0;
        public int Count => _rpcs.Count;

        readonly List<(uint, object[])> _rpcs;
        bool _sealed;

        public RpcBatch()
        {
            _rpcs = new List<(uint, object[])>();
        }

        public void AddRpc(uint methodNameHash, params object[] args)
        {
            if (_sealed)
            {
                throw new Exception("Attempt to add rpc to the sealed batch");
            }

            _rpcs.Add((methodNameHash, args));
        }

        public (uint, object[])[] Seal()
        {
            if (_sealed)
            {
                throw new Exception("Batch is already sealed");
            }

            _sealed = true;

            return _rpcs.ToArray();
        }
    }
}
