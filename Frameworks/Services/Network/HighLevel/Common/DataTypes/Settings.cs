using System;

namespace Network.Common.DataTypes
{
    public class Settings
    {
        /// <summary>
        /// Transport layer settings
        /// </summary>
        public Services.Network.LiteNetLibAdapter.Settings transportSettings;

        /// <summary>
        /// The maximum time to wait for RPC result before force finish it with <c>RpcResultTimeoutException</c>.
        /// </summary>
        public TimeSpan rpcResultTimeout = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The period of calling monitor that checks if RPC is expired.
        /// </summary>
        public TimeSpan rpcResultTimeoutMonitorPeriod = TimeSpan.FromSeconds(5);
    }
}
