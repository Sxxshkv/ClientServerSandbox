using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Network.Common.DataTypes;
using Services.Processes;
using Services.Processes.Extensions;
using Utilities.Operation;

namespace Network.Common
{
    public abstract class BaseRpcHandler<TProtocol>
        : BaseEndpoint<TProtocol>,
          IRpcHandler
    {
        readonly IProcessor _processor;

        protected BaseRpcHandler(IProcessor processor)
        {
            _processor = processor;
        }

        public IOperation<object> ExecuteMethodWithResult(uint methodNameHash, List<object> args)
        {
            return _processor.StartAsyncOperation<object>(
                result => ExecuteMethodWithResultProcess(result, methodNameHash, args)
            );
        }

        IEnumerator ExecuteMethodWithResultProcess(AsyncResult<object> asyncResult, uint methodNameHash,
            List<object> args)
        {
            if (!methods.TryGetValue(methodNameHash, out MethodInfo mi))
            {
                throw new MethodNotFoundException(methodNameHash);
            }

            if (mi.ReturnType == typeof(IEnumerator))
            {
                yield return ExecuteAsyncMethodWithResult(asyncResult, mi, args);
            }
            else
            {
                asyncResult.Set(mi.Invoke(this, args.ToArray()));
            }
        }

        public IOperation ExecuteVoidMethod(uint methodNameHash, List<object> args)
        {
            return _processor.StartAsyncOperation(() => ExecuteVoidMethodProcess(methodNameHash, args));
        }

        IEnumerator ExecuteVoidMethodProcess(uint methodNameHash, List<object> args)
        {
            if (!methods.TryGetValue(methodNameHash, out MethodInfo mi))
            {
                throw new MethodNotFoundException(methodNameHash);
            }

            if (mi.ReturnType == typeof(IEnumerator))
            {
                yield return (IEnumerator)mi.Invoke(this, args.ToArray());
            }
            else if (mi.ReturnType == typeof(void))
            {
                mi.Invoke(this, args.ToArray());
            }
            else
            {
                throw new Exception("Return type of rpc must be either void or IEnumerator");
            }
        }

        public void ExecuteSyncVoidMethod(uint methodNameHash, List<object> args)
        {
            if (!methods.TryGetValue(methodNameHash, out MethodInfo mi))
            {
                throw new MethodNotFoundException(methodNameHash);
            }

            if (mi.ReturnType == typeof(void))
            {
                mi.Invoke(this, args.ToArray());
            }
            else
            {
                throw new Exception("Return type of unreliable rpc must be void");
            }
        }

        IEnumerator ExecuteAsyncMethodWithResult(AsyncResult<object> syncResult, MethodInfo mi, List<object> args)
        {
            ParameterInfo returnParameter = mi
               .GetParameters()[0];

            Type parameterType = returnParameter.ParameterType;

            if (returnParameter.ParameterType.GetGenericTypeDefinition() != typeof(RpcResult<>))
            {
                throw new Exception("First parameter of async RpcWithResult must be of type Result<>");
            }

            object result = Activator.CreateInstance(parameterType);

            args.Insert(index: 0, result);

            yield return (IEnumerator)mi.Invoke(this, args.ToArray());

            syncResult.Set(((IRpcResultObjectGetter)result).Get());
        }
    }
}
