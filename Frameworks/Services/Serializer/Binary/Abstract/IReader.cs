using System.IO;

namespace Services.Serializer.Binary
{
    public interface IReader
    {
        object ReadObject(BinaryReader binaryReader);
    }
}
