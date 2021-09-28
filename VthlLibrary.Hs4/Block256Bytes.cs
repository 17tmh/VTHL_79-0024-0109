using System;
using System.Collections.Generic;
using System.Text;

namespace VthlLibrary.Hs4
{
    public class Block256Bytes : IByteArraySerializableWithFixedLength
    {
        public const int Length = 256;
        public int FixedLength { get { return Length; } }

        public byte[] Data { get; }

        private Block256Bytes(byte[] data)
        {
            Data = data;
        }

        public static Block256Bytes TryBuildFromByteArray(byte[] input)
        {
            if (input.Length != Length)
            {
                return null;
            }

            return new Block256Bytes(input);
        }


        public byte[] ToByteArray()
        {
            return Data;
        }

    }
}
