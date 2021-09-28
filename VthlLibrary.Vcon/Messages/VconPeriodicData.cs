using Json.Schema.Generation;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconPeriodicData : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public List<VconFrameAndTimeAndId> Data { get; set; }

        [JsonConstructor]
        public VconPeriodicData(VconHeader header, List<VconFrameAndTimeAndId> data)
        {
            Header = header;
            Data = data;
        }

        public VconPeriodicData(string sessionId, List<VconFrameAndTimeAndId> data)
        {
            Header = new VconHeader("PeriodicData", VconBase.VconToClient, sessionId);
            Data = data;
        }
    }
}