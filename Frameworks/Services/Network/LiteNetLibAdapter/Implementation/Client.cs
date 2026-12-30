using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using LiteNetLib;
using LiteNetLib.Utils;
using Network.ExceptionLogger;
using Services.Clock;
using Utilities.Events;
using Utilities.StateMachine;

namespace Services.Network.LiteNetLibAdapter.Implementation
{
    class Client : IClient
    {
        enum MessageType : byte
        {
            ReliableUncompressed = 0,
            ReliableCompressed = 1,
            Unreliable = 2,
            Ping = 3,
            Pong = 4
        }

        class DisconnectData : IDisconnectData
        {
            public Exception exception { get; set; }
            public byte[] receivedData { get; set; }
        }

        public IVersion version => _version;
        public IStateMachine<ClientState> stateMachine => _stateMachine;
        public bool hasReceivedMessages => _receivedMessages.Count > 0;
        public TimeSpan timeSinceLastActivity => TimeSpan.FromMilliseconds(_peer.TimeSinceLastReliableReceive);
        public IDisconnectData disconnectData => _disconnectData;
        public IEventWithException<Action<Exception>> onUnhandledException => _onUnhandledException;

        readonly StateMachine<ClientState> _stateMachine;
        readonly Version _version;
        readonly IClock _clock;
        readonly NetPeer _peer;
        readonly Queue<ArraySegment<byte>> _receivedMessages;
        readonly Settings _settings;
        readonly NetEvents _netEvents;
        readonly bool _connectionInitiator;
        readonly EventWithException<Action<Exception>> _onUnhandledException;
        readonly ArrayPool<byte> _bytesArrayPool;
        DisconnectRequest _disconnectRequest;
        DisconnectData _disconnectData;
        bool _pingInProgress;

        public Client(NetEvents netEvents, IClock clock, Settings settings, NetPeer peer, Version version,
            IExceptionLogger fallbackExceptionLogger, ArrayPool<byte> bytesArrayPool, bool connectionInitiator)
        {
            ClientState initialState = peer.ConnectionState switch
            {
                ConnectionState.Outgoing => ClientState.Connecting,
                ConnectionState.Connected => ClientState.Connected,
                ConnectionState.EndPointChange => ClientState.Connected,
                _ => throw new WrongUnderlyingClientStateException(peer.ConnectionState)
            };

            var stateMachine = new StateMachine<ClientState>(
                initialState,
                new[]
                {
                    (ClientState.Connecting, ClientState.Connected),
                    (ClientState.Connecting, ClientState.Disconnecting),
                    (ClientState.Connecting, ClientState.Disconnected),
                    (ClientState.Connected, ClientState.Disconnected),
                    (ClientState.Connected, ClientState.Disconnecting),
                    (ClientState.Disconnecting, ClientState.Disconnected)
                }
            );

            var onUnhandledException = new EventWithException<Action<Exception>>(fallbackExceptionLogger.Log);

            _receivedMessages = new Queue<ArraySegment<byte>>();
            _stateMachine = stateMachine;
            _peer = peer;
            _clock = clock;
            _version = version;
            _bytesArrayPool = bytesArrayPool;
            _settings = settings;
            _netEvents = netEvents;
            _connectionInitiator = connectionInitiator;
            _onUnhandledException = onUnhandledException;

            _clock.onTick.Subscribe(OnTick, OnProcessException);

            _netEvents.onNetworkReceive.Subscribe(OnReceived, OnProcessException);
            _netEvents.onPeerDisconnected.Subscribe(OnPeerDisconnected, OnProcessException);
            _netEvents.onPeerConnected.Subscribe(OnConnected, OnProcessException);
        }

        public void Send(byte[] message)
        {
            if (message.Length > _peer.Mtu)
            {
                // TODO: Do compress message

                SendBytesInternal(MessageType.ReliableCompressed, message, DeliveryMethod.ReliableOrdered);
            }
            else
            {
                SendBytesInternal(MessageType.ReliableUncompressed, message, DeliveryMethod.ReliableOrdered);
            }
        }

        public void SendUnreliably(byte[] message)
        {
            SendBytesInternal(MessageType.Unreliable, message, DeliveryMethod.Unreliable);
        }

        void SendPing()
        {
            if (_pingInProgress)
            {
                throw new Exception("Ping is already in progress");
            }

            _pingInProgress = true;

            SendBytesInternal(MessageType.Ping, Array.Empty<byte>(), DeliveryMethod.ReliableOrdered);
        }

        void SendPong()
        {
            SendBytesInternal(MessageType.Pong, Array.Empty<byte>(), DeliveryMethod.ReliableOrdered);
        }

        void SendBytesInternal(MessageType messageType, byte[] rawBytes, DeliveryMethod deliveryMethod)
        {
            var writer = new NetDataWriter();

            writer.Put((byte)messageType);

            if (rawBytes.Length > 0)
            {
                writer.Put(rawBytes);
            }

            _peer.Send(writer, deliveryMethod);
        }

        void IClient.Disconnect(byte[] data)
        {
            if (_stateMachine.state == ClientState.Disconnecting
             || _stateMachine.state == ClientState.Disconnected)
            {
                return;
            }

            DisconnectInternal(DisconnectRequest.NewDisconnectCalled(data));
        }

        void DisconnectInternal(DisconnectRequest disconnectRequest)
        {
            if (_peer.ConnectionState != ConnectionState.Disconnected)
            {
                _stateMachine.SetState(ClientState.Disconnecting);

                _disconnectRequest = disconnectRequest;

                _peer.Disconnect(disconnectRequest.dataToSend);
            }
            else if (disconnectRequest.exception != null)
            {
                _onUnhandledException.Fire(action => action(disconnectRequest.exception));
            }
        }

        public ArraySegment<byte> PeekMessage()
        {
            if (_receivedMessages.Count < 1)
            {
                throw new Exception("No messages");
            }

            return _receivedMessages.Peek();
        }

        public void PopMessage()
        {
            if (_receivedMessages.Count < 1)
            {
                throw new Exception("No messages");
            }

            ArraySegment<byte> message = _receivedMessages.Dequeue();

            _bytesArrayPool.Return(message.Array);
        }

        void OnTick()
        {
            if (_stateMachine.state == ClientState.Disconnecting)
            {
                return;
            }

            if (_peer.ConnectionState == ConnectionState.Disconnected)
            {
                // peer's OnDisconnected event can come later than tick detected client state change
                return;
            }

            if (_stateMachine.state == ClientState.Connected)
            {
                HandlePing();
            }
        }

        /// <summary>
        /// LiteNetLib provides its own ping mechanism, but it runs on a separate thread.
        /// This means the connection may appear alive even if the client has suspended or collapsed the game.
        ///
        /// To address this, the `TimeSinceLastReliableReceive` field was added to LiteNetLib.
        /// It tracks the time of the last packet received over the reliable channel.
        ///
        /// On top of this, a custom ping mechanism is implemented at this layer:
        /// the server sends a "Ping" message over the reliable channel and expects a "Pong" response.
        /// If the game is collapsed on the client side, "Pong" will never be sent,
        /// since it is triggered in `OnTick`, which is not invoked during pause.
        /// </summary>
        void HandlePing()
        {
            TimeSpan timeSinceLastReliableReceive = TimeSpan.FromMilliseconds(_peer.TimeSinceLastReliableReceive);
            bool timeToDisconnect = timeSinceLastReliableReceive >= _settings.disconnectTimeout;

            if (timeToDisconnect)
            {
                DisconnectInternal(DisconnectRequest.NewTimeout());
                return;
            }

            if (!_connectionInitiator
             && !_pingInProgress)
            {
                TimeSpan timeSinceLastReliableSend = TimeSpan.FromMilliseconds(_peer.TimeSinceLastReliableSend);

                if (timeSinceLastReliableSend >= _settings.pingInterval)
                {
                    SendPing();
                }
            }
        }

        void OnPeerDisconnected(DisconnectInfo disconnectInfo)
        {
            DisconnectData data = null;

            try
            {
                data = ParseDisconnectInfo(disconnectInfo);
            }
            finally
            {
                data ??= new DisconnectData
                {
                    exception = new UnknownDisconnectException()
                };

                SetDisconnected(data);
            }
        }

        DisconnectData ParseDisconnectInfo(DisconnectInfo disconnectInfo)
        {
            switch (disconnectInfo.Reason)
            {
                case LiteNetLib.DisconnectReason.Timeout:
                case LiteNetLib.DisconnectReason.Reconnect:
                case LiteNetLib.DisconnectReason.PeerNotFound:
                case LiteNetLib.DisconnectReason.ConnectionFailed:
                    return new DisconnectData
                    {
                        exception = new ConnectionLostException(disconnectInfo.Reason.ToString())
                    };

                case LiteNetLib.DisconnectReason.DisconnectPeerCalled:
                    return new DisconnectData
                    {
                        exception = _disconnectRequest.reason switch
                        {
                            DisconnectReason.DisconnectCalled => null,
                            DisconnectReason.InternalError => _disconnectRequest.exception,
                            DisconnectReason.Timeout => new ConnectionLostException(
                                _disconnectRequest.reason.ToString()
                            ),
                            _ => new ArgumentOutOfRangeException()
                        }
                    };

                case LiteNetLib.DisconnectReason.RemoteConnectionClose:
                    return HandleDisconnect(disconnectInfo);

                case LiteNetLib.DisconnectReason.ConnectionRejected:
                    return HandleConnectionReject(disconnectInfo);

                default:
                    throw new LiteNetLibDisconnectException(disconnectInfo);
            }
        }

        DisconnectData HandleConnectionReject(DisconnectInfo disconnectInfo)
        {
            if (disconnectInfo.AdditionalData.AvailableBytes == sizeof(int))
            {
                ArraySegment<byte> data = disconnectInfo.AdditionalData.GetRemainingBytesSegment();

                _version.remoteVersion = BitConverter.ToInt32(data);

                if (_version.localVersion != _version.remoteVersion)
                {
                    return new DisconnectData
                    {
                        exception = _version.localVersion > _version.remoteVersion
                            ? (Exception)new ClientIsNewerException()
                            : new ClientIsOlderException()
                    };
                }

                return new DisconnectData
                {
                    exception = new MaxConnectionsCountReachedException()
                };
            }

            return new DisconnectData
            {
                exception = new ConnectionLostException(LiteNetLib.DisconnectReason.ConnectionRejected.ToString())
            };
        }

        DisconnectData HandleDisconnect(DisconnectInfo disconnectInfo)
        {
            try
            {
                if (disconnectInfo.AdditionalData.AvailableBytes > 0)
                {
                    ArraySegment<byte> data = disconnectInfo.AdditionalData.GetRemainingBytesSegment();

                    var disconnectReason = (DisconnectReason)(sbyte)data[0];

                    return disconnectReason switch
                    {
                        DisconnectReason.InternalError => new DisconnectData
                        {
                            exception = new RemoteInternalErrorException()
                        },
                        DisconnectReason.DisconnectCalled => new DisconnectData
                        {
                            receivedData = data[1..]
                               .ToArray()
                        },
                        DisconnectReason.Timeout => new DisconnectData
                        {
                            exception = new ConnectionLostException(disconnectReason.ToString())
                        },
                        DisconnectReason.Unknown => new DisconnectData
                        {
                            exception = new UnknownDisconnectException()
                        },
                        _ => throw new ArgumentOutOfRangeException()
                    };
                }
            }
            finally
            {
                disconnectInfo.AdditionalData.Recycle();
            }

            return new DisconnectData
            {
                exception = new UnknownDisconnectException()
            };
        }

        void SetDisconnected(DisconnectData data)
        {
            _disconnectData = data;

            _netEvents.onPeerConnected.Unsubscribe(OnConnected);
            _netEvents.onPeerDisconnected.Unsubscribe(OnPeerDisconnected);
            _netEvents.onNetworkReceive.Unsubscribe(OnReceived);
            _clock.onTick.Unsubscribe(OnTick);

            foreach (ArraySegment<byte> message in _receivedMessages)
            {
                _bytesArrayPool.Return(message.Array!);
            }

            _receivedMessages.Clear();

            _stateMachine.SetState(ClientState.Disconnected);
        }

        void OnConnected()
        {
            _version.remoteVersion = _version.localVersion;

            if (_stateMachine.state == ClientState.Connected)
            {
                return;
            }

            _stateMachine.SetState(ClientState.Connected);
        }

        void OnReceived(NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            try
            {
                if (reader.AvailableBytes > 0)
                {
                    var messageType = (MessageType)reader.GetByte();

                    switch (messageType)
                    {
                        case MessageType.ReliableUncompressed:
                        case MessageType.Unreliable:
                            ArraySegment<byte> messageSegment = reader.GetRemainingBytesSegment();
                            byte[] message = _bytesArrayPool.Rent(messageSegment.Count);

                            Array.Copy(
                                messageSegment.Array!,
                                messageSegment.Offset,
                                message,
                                destinationIndex: 0,
                                messageSegment.Count
                            );

                            _receivedMessages.Enqueue(new ArraySegment<byte>(message, offset: 0, messageSegment.Count));
                            break;

                        case MessageType.ReliableCompressed:
                            ArraySegment<byte> compressedMessage = reader.GetRemainingBytesSegment();

                            using (var memStream = new MemoryStream(
                                compressedMessage.Array!,
                                compressedMessage.Offset,
                                compressedMessage.Count,
                                writable: false
                            ))
                            {
                                //TODO: Do Decompress message

                                _receivedMessages.Enqueue(compressedMessage);
                            }

                            break;

                        case MessageType.Ping:
                            SendPong();
                            break;

                        case MessageType.Pong:
                            if (!_pingInProgress)
                            {
                                throw new Exception("Unexpected pong");
                            }

                            _pingInProgress = false;

                            break;

                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
            }
            finally
            {
                reader.Recycle();
            }
        }

        void OnProcessException(Exception exception)
        {
            if (_stateMachine.state != ClientState.Disconnecting
             && _stateMachine.state != ClientState.Disconnected)
            {
                DisconnectInternal(DisconnectRequest.NewInternalError(exception));
            }
            else
            {
                _onUnhandledException.Fire(action => action(exception));
            }
        }
    }
}
