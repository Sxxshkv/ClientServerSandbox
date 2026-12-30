using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Network.Common;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Services.Clock;
using Services.Processes;
using Services.Timer;
using Settings = Network.Common.DataTypes.Settings;

namespace Services.Network.Client
{
    public class ConnectorFactory : IConnectorFactory
    {
        public const string AssemblyName = "_Connectors";

        readonly ParallelProcessor _parallelProcessor;
        readonly IProcessorDriver _processorDriver;
        readonly IRpcSenderFactory _rpcSenderFactory;
        readonly ITimer _timer;
        readonly IConnector _connector;
        readonly IExceptionLogger _defaultExceptionLogger;
        readonly IClock _clock;
        readonly Settings _settings;
        readonly Serializer.Binary.Serializer _serializer;
        readonly Dictionary<Type, Type> _connectorTypes;
        readonly ConnectorTypeFactory _connectorTypeFactory;
        readonly ModuleBuilder _moduleBuilder;

        public ConnectorFactory(ParallelProcessor parallelProcessor, IProcessorDriver processorDriver,
            IRpcSenderFactory rpcSenderFactory, ITimer timer, IConnector connector,
            IExceptionLogger defaultExceptionLogger, IClock clock, Settings settings,
            Serializer.Binary.Serializer serializer)
        {
            var assemblyName = new AssemblyName(AssemblyName);

            AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
                assemblyName,
                AssemblyBuilderAccess.Run
            );

            _rpcSenderFactory = rpcSenderFactory;
            _parallelProcessor = parallelProcessor;
            _processorDriver = processorDriver;
            _timer = timer;
            _connector = connector;
            _defaultExceptionLogger = defaultExceptionLogger;
            _clock = clock;
            _settings = settings;
            _serializer = serializer;
            _moduleBuilder = assemblyBuilder.DefineDynamicModule(AssemblyName);

            _connectorTypeFactory = new ConnectorTypeFactory();
            _connectorTypes = new Dictionary<Type, Type>();
        }

        public TConnectionInitiatorProtocol CreateConnector<TConnectionInitiatorProtocol>(
            ConnectionConfiguration connectionConfiguration, Action<Exception> onException)
            where TConnectionInitiatorProtocol : IRpcConnectionInitiator
        {
            Type protocolType = typeof(TConnectionInitiatorProtocol);

            if (!protocolType.IsInterface)
            {
                throw new Exception("Protocol must be an interface");
            }

            if (!_connectorTypes.TryGetValue(typeof(TConnectionInitiatorProtocol), out Type initiatorType))
            {
                initiatorType = _connectorTypeFactory.Create(
                    typeof(TConnectionInitiatorProtocol),
                    _moduleBuilder,
                    reliable: true
                );

                _connectorTypes.Add(typeof(TConnectionInitiatorProtocol), initiatorType);
            }

            var connectContext = new RpcConnection.ConnectContext
            {
                connectProcessor = _parallelProcessor,
                processorDriver = _processorDriver,
                rpcSenderFactory = _rpcSenderFactory,
                timer = _timer,
                connector = _connector,
                defaultExceptionLogger = _defaultExceptionLogger,
                clock = _clock,
                settings = _settings,
                serializer = _serializer,
                configuration = connectionConfiguration,
            };

            return (TConnectionInitiatorProtocol)Activator.CreateInstance(initiatorType, connectContext, onException);
        }
    }
}
