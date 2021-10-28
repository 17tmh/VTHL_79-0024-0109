using System;
using System.Collections.Generic;
using System.Text;


namespace VthlLibrary.Hs4
{
    public class ObjDirCanFrame : IByteArraySerializableWithFixedLength
    {
        public const int Length = sizeof(byte) + sizeof(UInt16) + ObjDirFrame.Length; // = 11
        public int FixedLength { get { return Length; } }

        public byte CanControl { get; set; }
        public UInt16 CanIdentifier { get; set; }
        public ObjDirFrame CanData { get; set; }

        public ObjDirCanFrame(byte canControl, UInt16 canIdentifier, ObjDirFrame canData)
        {
            CanControl = canControl;
            CanIdentifier = canIdentifier;
            CanData = canData;
        }

        public byte[] ToByteArray()
        {
            byte[][] arrays = {
                new byte[] {CanControl},
                BitConverter.GetBytes(CanIdentifier),
                CanData.ToByteArray()
            };

            byte[] returnArray = Utilities.ConcatenateAll(arrays);

            return returnArray;
        }

        public static ObjDirCanFrame TryBuildFromByteArray(byte[] input)
        {
            if (input.Length != ObjDirCanFrame.Length)
            {
                return null;
            }

            ObjDirResponse response = ObjDirResponse.TryBuildFromByteArray(input.SubArray(3, ObjDirFrame.Length));

            if(response == null)
            {
                return null;
            }
            
            byte canControl = input[0];
            UInt16 canIdentifier = BitConverter.ToUInt16(input, 1);

            /* Building was only successful if this return is reached. */
            return new ObjDirCanFrame(canControl, canIdentifier, response);
        }
    }

}
