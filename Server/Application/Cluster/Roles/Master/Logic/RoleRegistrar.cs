using System.Linq;
using Cluster.Roles.Master.Data;
using Cluster.Roles.Master.DataTypes;
using Monitoring.Log;

namespace Cluster.Roles.Master.Logic
{
    class RoleRegistrar
    {
        readonly RegisteredRolesRepository _registeredRolesRepository;
        readonly ILogger _logger;

        public RoleRegistrar(RegisteredRolesRepository registeredRolesRepository, ILogger logger)
        {
            _registeredRolesRepository = registeredRolesRepository;
            _logger = logger;
        }

        public void RegisterRole(IRegisteredRole role)
        {
            _registeredRolesRepository.RegisterRole(role);

            _logger.Log(Severity.Info, new LogData($"Role {role.GetType().FullName} registered"));
        }

        public void UnregisterRole(IRegisteredRole role)
        {
            if (_registeredRolesRepository.UnregisterRole(role))
            {
                _logger.Log(Severity.Info, new LogData($"Role {role.GetType().FullName} unregistered"));
            }
            else
            {
                throw new NonRegisteredRoleException(role);
            }
        }

        public T FindRole<T>()
            where T : class, IRegisteredRole
        {
            return _registeredRolesRepository.registeredRoles.FirstOrDefault(r => r is T) as T;
        }
    }
}
