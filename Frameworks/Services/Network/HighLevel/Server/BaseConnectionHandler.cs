using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Network.Common;
using Network.Common.DataTypes;
using Services.Processes;
using Utilities.Network;
using Utilities.Operation;

namespace Network.Server
{
    public abstract class BaseConnectionHandler<TProtocol, TDisconnectCodes>
        : BaseEndpoint<TProtocol>,
          IConnectionHandler
        where TProtocol : IRpcConnectionProtocol
        where TDisconnectCodes : BaseDisconnectCodes<TDisconnectCodes>
    {
        public string name => _name;

        readonly IProcessor _processor;
        readonly IExceptionHandler _exceptionHandler;
        readonly string _name;
        readonly IDictionary<string, IRpcConnection> _connections;

        protected BaseConnectionHandler(IProcessor processor, IExceptionHandler exceptionHandler)
        {
            _processor = processor;
            _exceptionHandler = exceptionHandler;
            _name = NetworkHelpers.GetHandlerName<TProtocol>();
            _connections = new Dictionary<string, IRpcConnection>();
        }

        public IOperation Connect(IRpcConnection connection, uint connectMethodHash, List<object> args)
        {
            var operation = new Operation();

            _processor.StartProcess(
                () => ConnectProcess(connection, connectMethodHash, operation, args),
                e => operation.SetException(e)
            );

            return operation;
        }

        public void Deinitialize()
        {
            IRpcConnection[] connections = _connections.Values.ToArray();

            foreach (IRpcConnection connection in connections)
            {
                connection.Disconnect(BaseDisconnectCodes<TDisconnectCodes>.ServerShutdown);
            }
        }

        MethodInfo GetOnlyMethod<T>()
            where T : Attribute
        {
            MethodInfo[] connectMethods = GetType()
               .GetMethods()
               .Where(
                    m => m.GetCustomAttributes(typeof(T), inherit: false)
                           .Length
                      > 0
                )
               .ToArray();

            if (connectMethods.Length < 1)
            {
                throw new Exception($"No method with attribute {typeof(T)} found");
            }

            if (connectMethods.Length > 1)
            {
                throw new Exception($"More than one methods with attribute {typeof(T)} found");
            }

            return connectMethods[0];
        }

        IEnumerator ConnectProcess(IRpcConnection connection, uint connectMethodHash, Operation operation,
            List<object> args)
        {
            if (connection.stateMachine.state == RpcConnectionState.Disconnected)
            {
                throw new Exception("Attempt to call connect method over disconnected connection");
            }

            var connectMethodArgs = new List<object>(args);
            connectMethodArgs.Insert(index: 0, connection);

            if (!methods.TryGetValue(connectMethodHash, out MethodInfo connectMethod))
            {
                throw new Exception("Connect method not found");
            }

            _connections.Add(connection.id, connection);

            connection.stateMachine.onStateChanged.Subscribe(
                newState => OnConnectionStateChanged(connection, newState),
                _exceptionHandler.OnException
            );

            if (connectMethod.ReturnType == typeof(IEnumerator))
            {
                yield return (IEnumerator)connectMethod.Invoke(this, connectMethodArgs.ToArray());
            }
            else
            {
                connectMethod.Invoke(this, connectMethodArgs.ToArray());
            }

            if (connection.stateMachine.state == RpcConnectionState.Disconnected)
            {
                throw new Exception("Disconnected while performing connect method");
            }

            operation.SetFinished();
        }

        void OnConnectionStateChanged(IRpcConnection connection, RpcConnectionState newState)
        {
            if (newState == RpcConnectionState.Disconnected)
            {
                _connections.Remove(connection.id);
            }
        }
    }
}
