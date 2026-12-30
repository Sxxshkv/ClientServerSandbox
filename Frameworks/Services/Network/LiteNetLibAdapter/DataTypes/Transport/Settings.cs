using System;

namespace Services.Network.LiteNetLibAdapter
{
    public class Settings
    {
        /// <summary>
        /// The interval after which a ping message is sent if no other messages
        /// have been transmitted during that time.
        /// </summary>
        public TimeSpan pingInterval = TimeSpan.FromSeconds(3);

        /// <summary>
        /// The maximum time to wait without receiving data before the connection is considered lost.
        /// </summary>
        public TimeSpan disconnectTimeout = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The size of the internal packet pool, corresponding to <c>PacketPoolSize</c> in LiteNetLib.
        /// </summary>
        public int packetPoolSize = 1000;

        /// <summary>
        /// The maximum number of attempts allowed when trying to establish a connection.
        /// </summary>
        public int maxConnectAttempts = 10;
    }
}
