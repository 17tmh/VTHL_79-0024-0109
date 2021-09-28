using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconFrameAndTimeAndId
    {
        [Required]
        public VconObjDirFrame ObjDirFrame { get; set; }
        [Required]
        public Int64 Timestamp { get; set; }
        [Required]
        public UInt32 SubscriptionId { get; set; }

        [JsonConstructor]
        public VconFrameAndTimeAndId(VconObjDirFrame objDirFrame, long timestamp, uint subscriptionId)
        {
            ObjDirFrame = objDirFrame;
            Timestamp = timestamp;
            SubscriptionId = subscriptionId;
        }
    }
}
