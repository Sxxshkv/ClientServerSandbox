using System.Collections.Generic;

namespace Cluster.Roles.Master.Data
{
    interface IRegisteredRole { }

    class RegisteredRolesRepository
    {
        public IReadOnlyList<IRegisteredRole> registeredRoles => _registeredRoles;

        readonly List<IRegisteredRole> _registeredRoles;

        public RegisteredRolesRepository()
        {
            _registeredRoles = new List<IRegisteredRole>();
        }

        public void RegisterRole(IRegisteredRole role)
        {
            _registeredRoles.Add(role);
        }

        public bool UnregisterRole(IRegisteredRole role)
        {
            return _registeredRoles.Remove(role);
        }
    }
}
