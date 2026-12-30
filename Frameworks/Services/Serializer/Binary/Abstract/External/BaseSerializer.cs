using System;
using System.IO;

namespace Services.Serializer.Binary
{
    public abstract class BaseSerializer<T> : ISerializer
    {
        Type ISerializer.type => typeof(T);

        void ISerializer.Serialize(object obj, IWriter writer, BinaryWriter binaryWriter)
        {
            Serialize((T)obj, writer, binaryWriter);
        }

        object ISerializer.Deserialize(IReader reader, BinaryReader binaryReader)
        {
            return Deserialize(reader, binaryReader);
        }

        protected abstract void Serialize(T obj, IWriter writer, BinaryWriter binaryWriter);
        protected abstract T Deserialize(IReader reader, BinaryReader binaryReader);
    }
}
