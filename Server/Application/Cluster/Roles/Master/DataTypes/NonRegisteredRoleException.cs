using System;
using Cluster.Roles.Master.Data;

namespace Cluster.Roles.Master.DataTypes
{
    sealed class NonRegisteredRoleException : Exception
    {
        public NonRegisteredRoleException(IRegisteredRole role)
            : base("Attempt to use non-registered role")
        {
            Data["RoleType"] = role.GetType()
               .FullName;
        }
    }
}
