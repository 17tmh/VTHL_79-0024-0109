using Json.Schema.Generation;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class SubscriptionDataAsync : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public List<VconFrameAndTimeAndId> Data { get; set; }

        [JsonConstructor]
        public SubscriptionDataAsync(Header header, List<VconFrameAndTimeAndId> data)
        {
            Header = header;
            Data = data;
        }

        public SubscriptionDataAsync(string sessionId, List<VconFrameAndTimeAndId> data)
        {
            Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
            Data = data;
        }
    }
}