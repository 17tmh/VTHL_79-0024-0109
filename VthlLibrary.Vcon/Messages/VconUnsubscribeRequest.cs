using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class  VconUnsubscribeRequest : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public UInt32 SubscriptionId { get; set; }

        [JsonConstructor]
        public VconUnsubscribeRequest(VconHeader header, uint subscriptionId)
        {
            Header = header;
            SubscriptionId = subscriptionId;
        }

        public VconUnsubscribeRequest()
        {
            Header = new VconHeader("UnsubscribeRequest", VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            SubscriptionId = 1;
        }
    }
}
