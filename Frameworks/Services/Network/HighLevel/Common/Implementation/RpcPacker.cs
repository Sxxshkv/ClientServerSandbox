using System;
using System.Collections.Generic;
using System.IO;
using Services.Serializer.Binary;

namespace Network.Common
{
    public class RpcPacker
    {
        const byte WithoutResultByte = 0;
        const byte WithResultByte = 1;

        readonly Serializer _serializer;

        public RpcPacker(Serializer serializer)
        {
            _serializer = serializer;
        }

        public byte[] PackMethod(uint methodNameHash, bool withResult, object[] methodArgs)
        {
            _serializer.ClearSerializationCache();

            var writer = new BinaryWriter(_serializer.cache);

            writer.Write(
                withResult
                    ? WithResultByte
                    : WithoutResultByte
            );

            writer.Write(methodNameHash);
            _serializer.WriteObject(methodArgs, writer);
            writer.Flush();

            return ((MemoryStream)writer.BaseStream).ToArray();
        }

        public void UnpackMethod(ArraySegment<byte> data, out uint methodNameHash, out bool withResult,
            out List<object> methodArgs)
        {
            using var memStream = new MemoryStream(data.Array!, data.Offset, data.Count, writable: false);
            using var reader = new BinaryReader(memStream);

            byte withResultByte = reader.ReadByte();

            withResult = withResultByte switch
            {
                WithoutResultByte => false,
                WithResultByte => true,
                var _ => throw new Exception("Unknown withResultByte")
            };

            methodNameHash = reader.ReadUInt32();

            object[] args = (object[])_serializer.ReadObject(reader);

            methodArgs = new List<object>(args);
        }

        public byte[] PackResult(object value)
        {
            _serializer.ClearSerializationCache();

            var writer = new BinaryWriter(_serializer.cache);
            _serializer.WriteObject(value, writer);
            writer.Flush();

            return ((MemoryStream)writer.BaseStream).ToArray();
        }

        public object UnpackResult(ArraySegment<byte> data)
        {
            using var memStream = new MemoryStream(data.Array!, data.Offset, data.Count, writable: false);
            using var reader = new BinaryReader(memStream);

            return _serializer.ReadObject(reader);
        }
    }
}
