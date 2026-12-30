using Cluster.Roles.Authorization.Data;

namespace Cluster.Roles.Authorization.Logic
{
    class RegistrationService
    {
        readonly AccountsRepository _accountsRepository;

        public RegistrationService(AccountsRepository accountsRepository)
        {
            _accountsRepository = accountsRepository;
        }

        public string RegistrationProcess(string publicPlayerId)
        {
            string loginToken = Guid.Guid.Generate();

            _accountsRepository.Register(loginToken, publicPlayerId);

            return loginToken;
        }
    }
}
