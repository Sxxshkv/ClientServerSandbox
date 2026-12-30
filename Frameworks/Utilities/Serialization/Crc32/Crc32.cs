namespace Utilities.Serialization
{
    public static class Crc32
    {
        public static uint Compute(string str)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(str);
            return Compute(bytes);
        }

        public static unsafe uint Compute(byte[] bytes)
        {
            uint crc = 0U;
            int size = bytes.Length;

            fixed (byte* buf = bytes)
            {
                byte* buf2 = buf;
                crc ^= ~0U; //0xFFFFFFFF

                while (size-- > 0)
                {
                    crc = Table.values[(crc ^ *buf2++) & 0xFF] ^ (crc >> 8);
                }
            }

            return crc ^ ~0U; //0xFFFFFFFF
        }
    }
}
