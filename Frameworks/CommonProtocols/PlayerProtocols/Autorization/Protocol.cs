using System.Collections;
using Network.Common;
using Network.Common.DataTypes;
using Network.Common.Protocol.Request;
using Utilities.Operation;

namespace Common.Protocols.Authorization
{
    public class ClusterNotInitializedException : BaseProtocolException { }
    public class WrongAccountCreationInfoException : BaseProtocolException { }
    public class InvalidCredentialsException : BaseProtocolException { }
    public class EmptyLoginTokenException : BaseProtocolException { }
    public class LoginTokenNotFoundException : BaseProtocolException { }

    public class AccountCreationInfo
    {
        public string publicPlayerId;
    }

    public class Account
    {
        public string loginToken;
    }

    public class ExistingAccount : Account
    {
        public string publicPlayerId;
    }

    public class PlayerServerClientInfo
    {
        public Host host;
        public string sessionToken;
    }

    public class RegistrationInfo
    {
        public Account account;
        public PlayerServerClientInfo playerServerClientInfo;
    }

    public interface IRequest : IRpcRequestProtocol<IRequest.ICaller, IRequest.IExecutor>
    {
        public interface IExecutor : IRpcRequestExecutor
        {
            IEnumerator ProvideAccountAndLogin(RpcResult<RegistrationInfo> rpcResult,
                AccountCreationInfo accountCreationInfo);

            IEnumerator Login(RpcResult<PlayerServerClientInfo> rpcResult, string loginToken);
        }

        public interface ICaller : IRpcRequestCaller
        {
            IOperation<RegistrationInfo> ProvideAccountAndLogin(AccountCreationInfo accountCreationInfo);
            IOperation<PlayerServerClientInfo> Login(string loginToken);
        }
    }
}
