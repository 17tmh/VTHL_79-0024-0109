using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectAccess
    {
        [Required]
        public byte AccessCode { get; set; }
        [Required]
        public UInt16 Address { get; set; }
        [Required]
        public byte Index { get; set; }
        [Required]
        public UInt32 Data { get; set; }


        [JsonConstructor]
        public ObjectAccess(byte accessCode, ushort address, byte index, uint data)
        {
            AccessCode = accessCode;
            Address = address;
            Index = index;
            Data = data;
        }
    }
}
