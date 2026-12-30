using System;
using System.Buffers;
using System.Collections.Generic;
using LiteNetLib;
using LiteNetLib.Layers;
using Network.ExceptionLogger;
using Services.Clock;

namespace Services.Network.LiteNetLibAdapter.Implementation
{
    public class Listener : IListener
    {
        public bool hasNewlyConnectedClients => _hasNewlyConnectedClients;

        bool _hasNewlyConnectedClients => _clients.Count > 0;

        readonly EventBasedNetListener _listener;
        readonly Queue<IClient> _clients;
        readonly NetManager _netManager;
        readonly IClock _clock;
        readonly Settings _settings;
        readonly IExceptionLogger _exceptionLogger;
        readonly IExceptionLogger _fallbackExceptionLogger;
        readonly ArrayPool<byte> _bytesArrayPool;
        readonly int _maxConcurrentConnections;
        readonly int _netVersion;

        public Listener(IClock clock, Settings settings, IExceptionLogger exceptionLogger,
            IExceptionLogger fallbackExceptionLogger, ArrayPool<byte> bytesArrayPool, int maxConcurrentConnections,
            ushort portToListen, int netVersion)
        {
            var listener = new EventBasedNetListener();

            var netManager = new NetManager(listener, new Crc32cLayer())
            {
                MtuOverride = 576, // safe MTU
                AllowPeerAddressChange = true,
                EnableStatistics = true,
                AutoRecycle = true,
                DisconnectTimeout = (int)settings.disconnectTimeout.TotalMilliseconds,
                MaxConnectAttempts = settings.maxConnectAttempts,
                PingInterval = (int)settings.pingInterval.TotalMilliseconds,
                PacketPoolSize = settings.packetPoolSize
            };

            netManager.Start(portToListen);

            _clients = new Queue<IClient>();
            _listener = listener;
            _netManager = netManager;
            _clock = clock;
            _settings = settings;
            _exceptionLogger = exceptionLogger;
            _fallbackExceptionLogger = fallbackExceptionLogger;
            _bytesArrayPool = bytesArrayPool;
            _maxConcurrentConnections = maxConcurrentConnections;
            _netVersion = netVersion;

            _listener.ConnectionRequestEvent += OnConnectionRequest;
            _clock.onTick.Subscribe(Tick);
        }

        void OnConnectionRequest(ConnectionRequest request)
        {
            ArraySegment<byte> netVersionBytes = request.Data.GetBytesSegment(4);
            int remoteNetVersion = BitConverter.ToInt32(netVersionBytes.Array, netVersionBytes.Offset);

            if (remoteNetVersion != _netVersion)
            {
                request.Reject(BitConverter.GetBytes(_netVersion));
            }
            else if (_netManager.ConnectedPeersCount >= _maxConcurrentConnections)
            {
                request.Reject(BitConverter.GetBytes(_netVersion));
            }
            else
            {
                NetPeer peer = request.Accept();

                try
                {
                    var client = new Client(
                        new NetEvents(_listener, peer),
                        _clock,
                        _settings,
                        peer,
                        new Version
                        {
                            localVersion = _netVersion,
                            remoteVersion = remoteNetVersion
                        },
                        _fallbackExceptionLogger,
                        _bytesArrayPool,
                        connectionInitiator: false
                    );

                    _clients.Enqueue(client);
                }
                catch (Exception e)
                {
                    _exceptionLogger.Log(e);
                }
            }
        }

        public IClient PopClient()
        {
            if (!_hasNewlyConnectedClients)
            {
                throw new Exception("No clients to consume");
            }

            return _clients.Dequeue();
        }

        public void Deinitialize()
        {
            _clock.onTick.Unsubscribe(Tick);

            _listener.ConnectionRequestEvent -= OnConnectionRequest;

            while (_hasNewlyConnectedClients)
            {
                _clients
                   .Dequeue()
                   .Disconnect();
            }

            _netManager.Stop();
        }

        void Tick()
        {
            _netManager.PollEvents();
        }
    }
}
