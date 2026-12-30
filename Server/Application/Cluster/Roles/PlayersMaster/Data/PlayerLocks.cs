using System;
using System.Collections.Generic;
using Utilities.Extentions;

namespace Cluster.Roles.PlayersMaster.Data
{
    public class PlayerLocks
    {
        public class Handler { }

        readonly Dictionary<long, Handler> _locks;

        public PlayerLocks()
        {
            _locks = new Dictionary<long, Handler>();
        }

        public Handler Lock(long playerId)
        {
            if (_locks.ContainsKey(playerId))
            {
                throw new Exception("Player already locked");
            }

            var handler = new Handler();
            _locks.Add(playerId, handler);
            return handler;
        }

        public void Unlock(Handler handler)
        {
            if (!_locks.TryFind(kv => kv.Value == handler, out KeyValuePair<long, Handler> pair))
            {
                throw new Exception("Player was not locked");
            }

            _locks.Remove(pair.Key);
        }

        public bool IsPlayerLocked(long playerId)
        {
            return _locks.ContainsKey(playerId);
        }
    }
}
