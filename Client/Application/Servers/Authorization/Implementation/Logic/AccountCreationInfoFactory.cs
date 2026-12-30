using Common.Protocols.Authorization;

namespace Client.Servers.Authorization.Logic
{
    class AccountCreationInfoFactory
    {
        readonly Services.LocalAccount.IModel _localAccountModel;

        public AccountCreationInfoFactory(Services.LocalAccount.IModel localAccountModel)
        {
            _localAccountModel = localAccountModel;
        }

        public AccountCreationInfo Generate()
        {
            return new AccountCreationInfo
            {
                publicPlayerId = _localAccountModel.publicPlayerId
            };
        }
    }
}
