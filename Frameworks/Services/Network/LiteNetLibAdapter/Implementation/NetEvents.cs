using System;
using LiteNetLib;
using Utilities.Events;

namespace Services.Network.LiteNetLibAdapter.Implementation
{
    class NetEvents
    {
        public IEventWithException<Action> onPeerConnected => _onPeerConnected;
        public IEventWithException<Action<DisconnectInfo>> onPeerDisconnected => _onPeerDisconnected;
        public IEventWithException<Action<NetPacketReader, byte, DeliveryMethod>> onNetworkReceive => _onNetworkReceive;

        readonly EventWithException<Action> _onPeerConnected;
        readonly EventWithException<Action<DisconnectInfo>> _onPeerDisconnected;
        readonly EventWithException<Action<NetPacketReader, byte, DeliveryMethod>> _onNetworkReceive;

        readonly EventBasedNetListener _listener;
        readonly NetPeer _peer;

        public NetEvents(EventBasedNetListener listener, NetPeer peer)
        {
            _listener = listener;
            _peer = peer;
            _onPeerConnected = new EventWithException<Action>(e => throw e);
            _onPeerDisconnected = new EventWithException<Action<DisconnectInfo>>(e => throw e);
            _onNetworkReceive = new EventWithException<Action<NetPacketReader, byte, DeliveryMethod>>(e => throw e);

            listener.PeerConnectedEvent += OnPeerConnected;
            listener.PeerDisconnectedEvent += OnPeerDisconnected;
            listener.NetworkReceiveEvent += OnNetworkReceive;
        }

        void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliverymethod)
        {
            if (peer == _peer)
            {
                _onNetworkReceive?.Fire(action => action(reader, channel, deliverymethod));
            }
        }

        void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectinfo)
        {
            if (peer == _peer)
            {
                _onPeerDisconnected?.Fire(action => action(disconnectinfo));

                _listener.PeerConnectedEvent -= OnPeerConnected;
                _listener.PeerDisconnectedEvent -= OnPeerDisconnected;
                _listener.NetworkReceiveEvent -= OnNetworkReceive;
            }
        }

        void OnPeerConnected(NetPeer peer)
        {
            if (peer == _peer)
            {
                _onPeerConnected?.Fire(action => action());
            }
        }
    }
}
