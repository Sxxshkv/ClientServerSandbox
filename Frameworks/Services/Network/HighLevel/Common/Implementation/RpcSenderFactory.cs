using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Utilities.Network;

namespace Network.Common
{
    public class RpcSenderFactory : IRpcSenderFactory
    {
        const string AssemblyName = "_RpcSenders";

        readonly Dictionary<Type, Type> _senderTypes;
        readonly RpcSenderTypeFactory _rpcSenderTypeFactory;
        readonly ModuleBuilder _moduleBuilder;

        public RpcSenderFactory()
        {
            var assemblyName = new AssemblyName(AssemblyName);

            AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
                assemblyName,
                AssemblyBuilderAccess.Run
            );

            _rpcSenderTypeFactory = new RpcSenderTypeFactory();
            _moduleBuilder = assemblyBuilder.DefineDynamicModule(AssemblyName);
            _senderTypes = new Dictionary<Type, Type>();
        }

        public TSenderProtocol GetSender<TSenderProtocol>(IRawRpcSender rawRpcSender)
            where TSenderProtocol : IRpcSender
        {
            Type protocolType = typeof(TSenderProtocol);

            if (!protocolType.IsInterface)
            {
                throw new Exception("Protocol must be an interface");
            }

            if (!_senderTypes.TryGetValue(typeof(TSenderProtocol), out Type senderType))
            {
                bool reliable = protocolType.DeclaringType!.GetCustomAttribute<UnreliableAttribute>(true) == null;

                senderType = _rpcSenderTypeFactory.Create(typeof(TSenderProtocol), _moduleBuilder, reliable);

                _senderTypes.Add(typeof(TSenderProtocol), senderType);
            }

            return (TSenderProtocol)Activator.CreateInstance(senderType, rawRpcSender);
        }
    }
}
