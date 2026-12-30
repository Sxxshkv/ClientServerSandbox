using System;
using System.Buffers;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using LiteNetLib;
using LiteNetLib.Layers;
using LiteNetLib.Utils;
using Network.ExceptionLogger;
using Services.Clock;
using Utilities.Events;

namespace Services.Network.LiteNetLibAdapter.Implementation
{
    public class Connector : IConnector
    {
        public IEventWithException<Action<EndPoint, SocketError>> onNetworkError => _onNetworkError;
        public IEventWithException<Action<DisconnectInfo>> onDisconnected => _onDisconnected;

        public int clientsCount => _netManagers.Count;

        readonly EventWithException<Action<EndPoint, SocketError>> _onNetworkError;
        readonly EventWithException<Action<DisconnectInfo>> _onDisconnected;
        readonly IClock _clock;
        readonly IExceptionLogger _defaultExceptionLogger;
        readonly ArrayPool<byte> _bytesArrayPool;
        readonly int _netVersion;
        readonly List<NetManager> _netManagers;
        bool _deinitialized;

        public Connector(IClock clock, IExceptionLogger defaultExceptionLogger, ArrayPool<byte> bytesArrayPool,
            int netVersion)
        {
            _onNetworkError = new EventWithException<Action<EndPoint, SocketError>>(null);
            _onDisconnected = new EventWithException<Action<DisconnectInfo>>(null);

            _clock = clock;
            _defaultExceptionLogger = defaultExceptionLogger;
            _bytesArrayPool = bytesArrayPool;
            _netVersion = netVersion;
            _netManagers = new List<NetManager>();

            clock.onTick.Subscribe(Tick);
        }

        public IClient Connect(ServerAddress serverAddress, Settings settings)
        {
            var listener = new EventBasedNetListener();

            listener.NetworkErrorEvent += OnNetworkError;
            listener.PeerDisconnectedEvent += OnPeerDisconnected;

            var netManager = new NetManager(listener, new Crc32cLayer())
            {
                MtuOverride = 576, // safe MTU
                EnableStatistics = false,
                AutoRecycle = true,
                DisconnectTimeout = (int)settings.disconnectTimeout.TotalMilliseconds,
                MaxConnectAttempts = settings.maxConnectAttempts,
                PingInterval = (int)settings.pingInterval.TotalMilliseconds,
                PacketPoolSize = settings.packetPoolSize
            };

            netManager.Start();

            var writer = new NetDataWriter();

            writer.Put(BitConverter.GetBytes(_netVersion));

            NetPeer peer = netManager.Connect(serverAddress.ip, serverAddress.port, writer);

            if (peer.ConnectionState == ConnectionState.Disconnected)
            {
                throw new ConnectionLostException("'connect' returned disconnected peer");
            }

            var client = new Client(
                new NetEvents(listener, peer),
                _clock,
                settings,
                peer,
                new Version
                {
                    localVersion = _netVersion
                },
                _defaultExceptionLogger,
                _bytesArrayPool,
                connectionInitiator: true
            );

            _netManagers.Add(netManager);

            client.stateMachine.onStateChanged.Subscribe(
                state =>
                {
                    if (state == ClientState.Disconnected)
                    {
                        netManager.Stop();

                        listener.NetworkErrorEvent -= OnNetworkError;
                        listener.PeerDisconnectedEvent -= OnPeerDisconnected;

                        _netManagers.Remove(netManager);
                    }
                }
            );

            return client;
        }

        public void Deinitialize()
        {
            _clock.onTick.Unsubscribe(Tick);

            foreach (NetManager netManager in _netManagers.ToArray())
            {
                netManager.Stop();
            }

            _netManagers.Clear();
            _deinitialized = true;
        }

        void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            _onDisconnected.Fire(action => action(disconnectInfo));
        }

        void OnNetworkError(IPEndPoint endpoint, SocketError socketError)
        {
            _onNetworkError.Fire(action => action(endpoint, socketError));
        }

        void Tick()
        {
            for (int i = _netManagers.Count - 1; i >= 0; i--)
            {
                _netManagers[i]
                   .PollEvents();

                if (_deinitialized)
                {
                    return;
                }
            }
        }
    }
}
