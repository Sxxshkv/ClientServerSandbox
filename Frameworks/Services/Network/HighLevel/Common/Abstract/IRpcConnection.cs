using System;
using Network.Common.DataTypes;
using Utilities.Events;
using Utilities.Network;
using Utilities.Operation;
using Utilities.StateMachine;

namespace Network.Common
{
    public abstract class BaseDisconnectData { }

    /// <summary>
    /// Indicates that the connection was terminated gracefully.
    /// </summary>
    public class DisconnectWithCode : BaseDisconnectData
    {
        public readonly byte code;
        public readonly ArraySegment<byte> payload;

        public DisconnectWithCode(byte code, ArraySegment<byte> payload)
        {
            this.code = code;
            this.payload = payload;
        }
    }

    /// <summary>
    /// Indicates that the connection was interrupted due to an internal error,
    /// rather than a normal disconnect initiated by either side.
    /// </summary>
    public class DisconnectWithException : BaseDisconnectData
    {
        public readonly Exception exception;

        public DisconnectWithException(Exception exception)
        {
            this.exception = exception;
        }
    }

    /// <summary>
    /// High-level connection that allows RPC handler registration
    /// and provides senders to initiate remote procedure calls.
    /// </summary>
    public interface IRpcConnection
    {
        /// <summary>
        /// Invoked when an outgoing RPC has been sent. Providing IOperation and method hash.
        /// </summary>
        event Action<IOperation, uint> onRpcProcessingStarted;

        /// <summary>
        /// Unique identifier for the connection. It does not necessarily match between client and server.
        /// </summary>
        string id { get; }

        /// <summary>
        /// Time since any bytes were received from the reliable channel.
        /// </summary>
        TimeSpan timeSinceLastActivity { get; }

        /// <summary>
        /// Provides current connection state and onStateChanged callback.
        /// </summary>
        IStateMachine<RpcConnectionState> stateMachine { get; }

        /// <summary>
        /// Data associated with the disconnection, populated after the
        /// connection transitions into <c>RpcConnectionState.Disconnected</c>.
        /// </summary>
        BaseDisconnectData disconnectData { get; }

        /// <summary>
        /// Invoked when any non-RPC exception occurs (e.g. during disconnect, during clock tick).
        /// </summary>
        IEventWithException<Action<Exception>> onUnhandledException { get; }

        /// <summary>
        /// Invoked when any RPC, whether outgoing or incoming, throws an exception during execution or handling.
        /// </summary>
        IEventWithException<Action<Exception>> onRpcException { get; }

        /// <summary>
        /// Use for adding and removing RPC handlers
        /// </summary>
        IHandlers handlers { get; }

        /// <summary>
        /// Initiates a disconnect with the provided code and data.
        /// The data must fit within a single packet and therefore cannot exceed approximately 450 bytes.
        /// </summary>
        void Disconnect(ICode code, byte[] data = null);

        /// <summary>
        /// Generates provided IRpcSender interface implementation
        /// </summary>
        TSenderProtocol GetSender<TSenderProtocol>()
            where TSenderProtocol : IRpcSender;

        /// <summary>
        /// Sends a batch of RPCs that are guaranteed to execute
        /// in the same order in which they appear in the batch.
        /// </summary>
        IOperation SendBatch(RpcBatch batch);

        /// <summary>
        /// A key-value pair that will be attached to the <c>Data</c> property of all generated exceptions.
        /// </summary>
        void AddDetail(string key, object value);
    }
}
