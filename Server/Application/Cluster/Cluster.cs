namespace Cluster
{
    public class Cluster
    {
        readonly Roles.Repository _repository;
        readonly Roles.RolesFactory _rolesFactory;

        public Cluster(Services.DI.IContainer diContainer)
        {
            _repository = new Roles.Repository();
            _rolesFactory = new Roles.RolesFactory(diContainer);
        }

        public void Initialize()
        {
            _repository.AddRoles(_rolesFactory.CreateRoles());
        }

        public void Deinitialize()
        {
            foreach (Roles.IRole role in _repository.roles)
            {
                role.Deinitialize();
            }

            _repository.ClearRoles();
        }
    }
}
