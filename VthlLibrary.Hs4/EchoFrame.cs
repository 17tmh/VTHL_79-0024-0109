using System;
using System.Collections.Generic;
using System.Text;

namespace VthlLibrary.Hs4
{
    public class EchoFrame : IByteArraySerializableWithFixedLength
    {
        public const int Length = 11;
        public int FixedLength { get { return Length; } }

        public byte[] Data { get; }

        private EchoFrame(byte[] data)
        {
            Data = data;
        }

        public static EchoFrame TryBuildFromByteArray(byte[] input)
        {
            if(input.Length != Length)
            {
                return null;
            }

            return new EchoFrame(input);
        }


        public byte[] ToByteArray()
        {
            return Data;
        }

    }
}
