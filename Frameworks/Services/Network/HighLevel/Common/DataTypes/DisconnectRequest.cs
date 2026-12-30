using System;
using Utilities.Network;

namespace Network.Common.DataTypes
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

        public static DisconnectRequest NewDisconnectCalled(ICode code, byte[] dataToSend = null)
        {
            return new DisconnectRequest(
                DisconnectReason.DisconnectCalled,
                exception: null,
                Unite(DisconnectReason.DisconnectCalled, code, dataToSend)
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

        static byte[] Unite(DisconnectReason disconnectReason, ICode code, byte[] dataToSend)
        {
            if (dataToSend == null
             || dataToSend.Length == 0)
            {
                return BytesHelpers.Unite(
                    ToBytes(disconnectReason),
                    new[]
                    {
                        code.value
                    }
                );
            }

            return BytesHelpers.Unite(
                ToBytes(disconnectReason),
                new[]
                {
                    code.value
                },
                dataToSend
            );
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
