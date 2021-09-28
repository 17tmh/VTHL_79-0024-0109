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

        public string ToHexView(bool isFloatData)
        {
            StringBuilder returnStr = new StringBuilder();

            returnStr.Append($"{RequestResponseCode.ToString("X2")} | ");
            returnStr.Append($"{BitConverter.GetBytes(Address).GetStringRepr()} | ");
            returnStr.Append($"{Index.ToString("X2")} | ");
            returnStr.Append($"{BitConverter.GetBytes(Data).GetStringRepr()} = ");

            if (isFloatData)
            {
                returnStr.Append(DataAsFloat.ToString("0.0######"));
            }
            else
            {
                returnStr.Append(Data.ToString());
            }

            return returnStr.ToString();
        }


        public byte[] ToByteArray()
        {
            byte[][] jaggedArray = {
                new byte[] {RequestResponseCode},
                BitConverter.GetBytes(Address),
                new byte[] {Index},
                BitConverter.GetBytes(Data),
            };

            byte[] returnArray = Utilities.Combine(jaggedArray);

            return returnArray;
        }

    }
}
