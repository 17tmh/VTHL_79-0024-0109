using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconDirectResponse : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public VconObjDirFrame ObjDirFrame { get; set; }
        [Required]
        public Int64 Timestamp { get; set; }

        [JsonConstructor]
        public VconDirectResponse(VconHeader header, VconObjDirFrame objDirFrame, long timestamp)
        {
            Header = header;
            ObjDirFrame = objDirFrame;
            Timestamp = timestamp;
        }

        public VconDirectResponse(string sessionId, VconObjDirFrame objDirFrame, Int64 timestamp)
        {
            Header = new VconHeader("DirectResponse", VconBase.VconToClient, sessionId);
            ObjDirFrame = objDirFrame;
            Timestamp = timestamp;
        }
 
    }
}
