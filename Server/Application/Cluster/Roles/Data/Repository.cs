using System.Collections.Generic;

namespace Cluster.Roles
{
    public class Repository
    {
        public IReadOnlyList<IRole> roles => _roles;

        readonly List<IRole> _roles;

        public Repository()
        {
            _roles = new List<IRole>();
        }

        public void AddRoles(IRole[] roles)
        {
            _roles.AddRange(roles);
        }

        public void ClearRoles()
        {
            _roles.Clear();
        }
    }
}
