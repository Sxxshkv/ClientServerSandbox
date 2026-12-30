using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Network.Common;
using Network.Common.DataTypes;
using Network.Common.Protocol.Request;
using Services.Processes;
using Utilities.Network;
using Utilities.Operation;

namespace Network.Server
{
    public abstract class BaseRequestHandler<TProtocol>
        : BaseEndpoint<TProtocol>,
          IRequestHandler
        where TProtocol : IRpcRequestProtocol
    {
        readonly IProcessor _processor;
        readonly IExceptionHandler _exceptionHandler;

        protected BaseRequestHandler(IProcessor processor, IExceptionHandler exceptionHandler)
        {
            _processor = processor;
            _exceptionHandler = exceptionHandler;
        }

        public IOperation<object> Execute(uint methodHash, IReadOnlyList<object> args)
        {
            var operation = new Operation<object>();

            _processor.StartProcess(
                () => ExecuteMethodProcess(operation, methodHash, args),
                exception =>
                {
                    exception.Data["RequestMethod"] = NetworkHelpers.SafeGetMethodNameByHash(methodHash);

                    operation.SetException(exception);
                    _exceptionHandler.OnException(exception);
                }
            );

            return operation;
        }

        IEnumerator ExecuteMethodProcess(Operation<object> operation, uint methodHash, IReadOnlyList<object> args)
        {
            if (!methods.TryGetValue(methodHash, out MethodInfo requestMethod))
            {
                throw new Exception("Request handler method not found");
            }

            if (requestMethod.ReturnType == typeof(void))
            {
                throw new Exception("Return parameter of request method cannot be void");
            }

            if (requestMethod.ReturnType == typeof(IEnumerator))
            {
                ParameterInfo returnParameter = requestMethod
                   .GetParameters()[0];

                if (returnParameter.ParameterType.IsGenericType
                 && returnParameter.ParameterType.GetGenericTypeDefinition() == typeof(RpcResult<>))
                {
                    var result = (IRpcResultObjectGetter)Activator.CreateInstance(returnParameter.ParameterType);
                    var extendedArgs = new List<object>(args);

                    extendedArgs.Insert(index: 0, result);
                    yield return (IEnumerator)requestMethod.Invoke(this, extendedArgs.ToArray());

                    operation.SetResult(result.Get());
                }
                else
                {
                    yield return (IEnumerator)requestMethod.Invoke(this, args.ToArray());

                    operation.SetResult(result: true);
                }
            }
            else
            {
                operation.SetResult(requestMethod.Invoke(this, args.ToArray()));
            }
        }
    }
}
