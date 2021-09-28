using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconDirectRequest : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public VconObjDirFrame ObjDirFrame { get; set; }

        [JsonConstructor]
        public VconDirectRequest(VconHeader header, VconObjDirFrame objDirFrame)
        {
            Header = header;
            ObjDirFrame = objDirFrame;
        }

        public VconDirectRequest(Byte accessCode, UInt16 address, Byte index, UInt32 data)
        {
            Header = new VconHeader("DirectRequest", VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            ObjDirFrame = new VconObjDirFrame(accessCode, address, index, data);
        }

    }
}
