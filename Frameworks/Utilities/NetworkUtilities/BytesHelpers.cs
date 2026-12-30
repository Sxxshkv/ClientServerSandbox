using System;

namespace Utilities.Network
{
    public static class BytesHelpers
    {
        public static byte[] Unite(params byte[][] components)
        {
            int resultLength = 0;

            for (int i = 0; i < components.Length; i++)
            {
                resultLength += components[i].Length;
            }

            byte[] result = new byte[resultLength];
            int pointer = 0;

            for (int i = 0; i < components.Length; i++)
            {
                components[i]
                   .CopyTo(result, pointer);

                pointer += components[i].Length;
            }

            return result;
        }

        public static byte[] Subarray(this byte[] target, int startIndex)
        {
            return target.Subarray(startIndex, target.Length - startIndex);
        }

        public static byte[] Subarray(this byte[] target, int startIndex, int length)
        {
            byte[] result = new byte[length];

            Array.Copy(
                target,
                startIndex,
                result,
                0,
                length
            );

            return result;
        }
    }
}
