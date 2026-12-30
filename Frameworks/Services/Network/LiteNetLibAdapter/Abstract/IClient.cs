using System;
using Utilities.Events;
using Utilities.StateMachine;

namespace Services.Network.LiteNetLibAdapter
{
    public enum ClientState
    {
        Connecting,
        Connected,
        Disconnecting,
        Disconnected
    }

    public interface IDisconnectData
    {
        Exception exception { get; }
        byte[] receivedData { get; }
    }

    public interface IClient
    {
        /// <summary>
        /// Gets a value indicating whether there are pending messages in the received messages queue.
        /// </summary>
        bool hasReceivedMessages { get; }

        /// <summary>
        /// Provides current connection state and onStateChanged callback.
        /// </summary>
        IStateMachine<ClientState> stateMachine { get; }

        /// <summary>
        /// Time since any bytes were received from the reliable channel.
        /// </summary>
        TimeSpan timeSinceLastActivity { get; }

        /// <summary>
        /// Data associated with the disconnection, populated after the
        /// client transitions into <c>ClientState.Disconnected</c>.
        /// </summary>
        IDisconnectData disconnectData { get; }

        /// <summary>
        /// Invoked when any internal exception occurs (e.g. during disconnect, during clock tick).
        /// </summary>
        IEventWithException<Action<Exception>> onUnhandledException { get; }

        /// <summary>
        /// Initiates a disconnect with the provided data.
        /// The data must fit within a single packet and therefore cannot exceed approximately 450 bytes.
        /// </summary>
        void Disconnect(byte[] data = null);

        /// <summary>
        /// Sends a message reliably to the remote endpoint.
        /// </summary>
        void Send(byte[] message);

        /// <summary>
        /// Sends a message to the remote endpoint without reliability guarantees.
        /// </summary>
        void SendUnreliably(byte[] message);

        /// <summary>
        /// Returns the next received message in the queue without removing it.
        /// </summary>
        ArraySegment<byte> PeekMessage();

        /// <summary>
        /// Removes the next received message from the queue.
        /// </summary>
        void PopMessage();
    }
}
