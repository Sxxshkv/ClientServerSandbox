using System.Collections;
using Network.Common.DataTypes;
using Services.Network.LiteNetLibAdapter;
using Services.Processes;
using Utilities.Operation;

namespace Client.Services.HostResolver
{
    public class HostResolver
    {
        public Operation<ServerAddress> operation => _operation;

        readonly Operation<ServerAddress> _operation;

        public HostResolver(ParallelProcessor parallelProcessor, Host host)
        {
            _operation = new Operation<ServerAddress>();

            parallelProcessor.StartProcess(() => Process(host), _operation.SetException);
        }

        IEnumerator Process(Host host)
        {
            var serverAddressResult = new AsyncResult<ServerAddress>();
            yield return host.ResolveHost(serverAddressResult);

            ServerAddress serverAddress = serverAddressResult.Get();
            _operation.SetResult(serverAddress);
        }
    }
}
