using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class  ObjectSubscribeRequest : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public ObjectAccess ObjDirFrame { get; set; }
        [Required]
        public UInt32 Period { get; set; }

        [JsonConstructor]
        public ObjectSubscribeRequest(Header header, ObjectAccess objDirFrame, uint period)
        {
            Header = header;
            ObjDirFrame = objDirFrame;
            Period = period;
        }

        public ObjectSubscribeRequest(Byte accessCode, UInt16 address, Byte index, UInt32 data, UInt32 period)
        {
            Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            ObjDirFrame = new ObjectAccess(accessCode, address, index, data);
            Period = period;
        }
    }
}
