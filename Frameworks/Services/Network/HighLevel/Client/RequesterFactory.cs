using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Network.Common.DataTypes;
using Network.Common.Protocol.Request;
using Network.ExceptionLogger;
using Services.Network.LiteNetLibAdapter;
using Services.Clock;
using Services.Processes;
using Services.Serializer.Binary;
using Services.Timer;
using Settings = Network.Common.DataTypes.Settings;

namespace Services.Network.Client
{
    public class RequesterFactory : IRequesterFactory
    {
        const string AssemblyName = "_Requesters";

        readonly ParallelProcessor _parallelProcessor;
        readonly IProcessorDriver _processorDriver;
        readonly ITimer _timer;
        readonly IConnector _connector;
        readonly Settings _settings;
        readonly IClock _clock;
        readonly IExceptionLogger _defaultExceptionLogger;
        readonly Serializer.Binary.Serializer _serializer;
        readonly Dictionary<Type, Type> _requesterTypes;
        readonly RequesterTypeFactory _requesterTypeFactory;
        readonly ModuleBuilder _moduleBuilder;

        public RequesterFactory(ParallelProcessor parallelProcessor, IProcessorDriver processorDriver, ITimer timer,
            IConnector connector, Settings settings, IClock clock,
            IExceptionLogger defaultExceptionLogger, Serializer.Binary.Serializer serializer)
        {
            var assemblyName = new AssemblyName(AssemblyName);

            AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(
                assemblyName,
                AssemblyBuilderAccess.Run
            );

            _requesterTypeFactory = new RequesterTypeFactory();
            _moduleBuilder = assemblyBuilder.DefineDynamicModule(AssemblyName);
            _parallelProcessor = parallelProcessor;
            _processorDriver = processorDriver;
            _timer = timer;
            _connector = connector;
            _settings = settings;
            _clock = clock;
            _defaultExceptionLogger = defaultExceptionLogger;
            _serializer = serializer;
            _requesterTypes = new Dictionary<Type, Type>();
        }

        public TCallerProtocol GetRequester<TCallerProtocol>(RequestConfiguration requestConfiguration)
            where TCallerProtocol : IRpcRequestCaller
        {
            Type protocolType = typeof(TCallerProtocol);

            if (!protocolType.IsInterface)
            {
                throw new Exception("Protocol must be an interface");
            }

            if (!_requesterTypes.TryGetValue(typeof(TCallerProtocol), out Type callerType))
            {
                callerType = _requesterTypeFactory.Create(typeof(TCallerProtocol), _moduleBuilder, reliable: true);
                _requesterTypes.Add(typeof(TCallerProtocol), callerType);
            }

            var requestContext = new RpcConnection.RequestContext
            {
                requestProcessor = _parallelProcessor,
                processorDriver = _processorDriver,
                clock = _clock,
                defaultExceptionLogger = _defaultExceptionLogger,
                serializer = _serializer,
                timer = _timer,
                connector = _connector,
                settings = _settings,
                configuration = requestConfiguration
            };

            return (TCallerProtocol)Activator.CreateInstance(callerType, requestContext);
        }
    }
}
