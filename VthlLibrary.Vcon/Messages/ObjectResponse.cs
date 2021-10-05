using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class ObjectResponse : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public ObjectAccess ObjDirFrame { get; set; }
        [Required]
        public Int64 Timestamp { get; set; }

        [JsonConstructor]
        public ObjectResponse(Header header, ObjectAccess objDirFrame, long timestamp)
        {
            Header = header;
            ObjDirFrame = objDirFrame;
            Timestamp = timestamp;
        }

        public ObjectResponse(string sessionId, ObjectAccess objDirFrame, Int64 timestamp)
        {
            Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
            ObjDirFrame = objDirFrame;
            Timestamp = timestamp;
        }
 
    }
}
