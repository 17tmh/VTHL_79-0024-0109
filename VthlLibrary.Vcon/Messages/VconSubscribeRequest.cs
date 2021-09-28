using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class  VconSubscribeRequest : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public VconObjDirFrame ObjDirFrame { get; set; }
        [Required]
        public UInt32 Period { get; set; }

        [JsonConstructor]
        public VconSubscribeRequest(VconHeader header, VconObjDirFrame objDirFrame, uint period)
        {
            Header = header;
            ObjDirFrame = objDirFrame;
            Period = period;
        }

        public VconSubscribeRequest(Byte accessCode, UInt16 address, Byte index, UInt32 data, UInt32 period)
        {
            Header = new VconHeader("SubscribeRequest", VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            ObjDirFrame = new VconObjDirFrame(accessCode, address, index, data);
            Period = period;
        }
    }
}
