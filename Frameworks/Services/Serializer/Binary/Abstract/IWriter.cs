using System.IO;

namespace Services.Serializer.Binary
{
    public interface IWriter
    {
        void WriteObject(object obj, BinaryWriter binaryWriter);
    }
}
