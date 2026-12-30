using System;
using Utilities.Network;

namespace Services.Network.LiteNetLibAdapter.Implementation
{
    class DisconnectRequest
    {
        public DisconnectReason reason => _reason;
        public Exception exception => _exception;
        public byte[] dataToSend => _dataToSend;

        readonly DisconnectReason _reason;
        readonly Exception _exception;
        readonly byte[] _dataToSend;

        DisconnectRequest(DisconnectReason reason, Exception exception, byte[] dataToSend)
        {
            _reason = reason;
            _exception = exception;
            _dataToSend = dataToSend;
        }

        public static DisconnectRequest NewDisconnectCalled(byte[] dataToSend = null)
        {
            return new DisconnectRequest(
                DisconnectReason.DisconnectCalled,
                exception: null,
                Unite(DisconnectReason.DisconnectCalled, dataToSend)
            );
        }

        public static DisconnectRequest NewInternalError(Exception exception)
        {
            return new DisconnectRequest(
                DisconnectReason.InternalError,
                exception,
                ToBytes(DisconnectReason.InternalError)
            );
        }

        public static DisconnectRequest NewTimeout()
        {
            return new DisconnectRequest(DisconnectReason.Timeout, exception: null, ToBytes(DisconnectReason.Timeout));
        }

        static byte[] Unite(DisconnectReason disconnectReason, byte[] dataToSend)
        {
            if (dataToSend == null
             || dataToSend.Length == 0)
            {
                return ToBytes(disconnectReason);
            }

            return BytesHelpers.Unite(ToBytes(disconnectReason), dataToSend);
        }

        static byte[] ToBytes(DisconnectReason disconnectReason)
        {
            return new[]
            {
                (byte)disconnectReason
            };
        }
    }
}
