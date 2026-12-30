using System;
using System.IO;

namespace Services.Serializer.Binary
{
    public interface ISerializer
    {
        Type type { get; }

        void Serialize(object obj, IWriter writer, BinaryWriter binaryWriter);
        object Deserialize(IReader reader, BinaryReader binaryReader);
    }
}
