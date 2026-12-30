using Utilities.Operation;

namespace Network.Common.DataTypes
{
    public class ConnectOperation
        : Operation,
          IConnectOperation
    {
        public IRpcConnection connection => _connection;

        readonly IRpcConnection _connection;

        public ConnectOperation(IRpcConnection connection)
        {
            _connection = connection;
        }
    }
}
