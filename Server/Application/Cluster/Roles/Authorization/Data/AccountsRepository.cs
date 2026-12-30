using System.Collections.Generic;
using Cluster.Roles.Authorization.DataTypes;

namespace Cluster.Roles.Authorization.Data
{
    class AccountsRepository
    {
        readonly Dictionary<string, AccountInfo> _accounts;
        long _nextAccountId;

        public AccountsRepository()
        {
            _accounts = new Dictionary<string, AccountInfo>();
        }

        public bool TryGet(string loginToken, out AccountInfo account)
        {
            return _accounts.TryGetValue(loginToken, out account);
        }

        public void Register(string loginToken, string publicPlayerId)
        {
            _accounts.Add(loginToken, new AccountInfo
            {
                publicPlayerId = publicPlayerId,
                playerId = ++_nextAccountId
            });
        }
    }
}
