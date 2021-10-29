using System;
using System.Text;

namespace VthlLibrary.Hs4
{
    public abstract class ObjDirFrame : IByteArraySerializableWithFixedLength
    {
        public const int Length = sizeof(byte) + sizeof(UInt16) + sizeof(byte) + sizeof(UInt32); // = 8
        public int FixedLength { get { return Length; } }

        public byte RequestResponseCode { get; protected set; }
        public UInt16 Address { get; protected set; }
        public byte Index { get; protected set; }
        public UInt32 Data { get; protected set; }

        public byte DataAsByte { get { return (byte)Data; } }
        public UInt16 DataAsUInt16 { get { return (UInt16)Data; } }
        public UInt32 DataAsUInt32 { get { return Data; } } // Offer alternative to Data for reasons of consistency.
        public float DataAsFloat { get { return BitConverter.ToSingle(BitConverter.GetBytes(Data), 0); } }

        public string ToHexView2(bool isFloatData)
        {
            byte[] array = ToByteArray();
            string result =  $"{array[0].ToHex()} | {array[1].ToHex()} {array[2].ToHex()} | {array[3].ToHex()} | " +
                             $"{array[4].ToHex()} {array[5].ToHex()} {array[6].ToHex()} {array[7].ToHex()}";
            if (isFloatData)
            {
                result += $" = {DataAsFloat.ToString("0.0######")}";
            }
            else
            {
                result += $" = {Data.ToString()}";
            }
            return result;
        }

            public byte[] ToByteArray()
        {
            byte[][] jaggedArray = {
                new byte[] {RequestResponseCode},
                BitConverter.GetBytes(Address),
                new byte[] {Index},
                BitConverter.GetBytes(Data),
            };
            return jaggedArray.ConcatenateAll();
        }

    }
}
