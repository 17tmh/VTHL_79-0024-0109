using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class  UnsubscribeRequest : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public UInt32 SubscriptionId { get; set; }

        [JsonConstructor]
        public UnsubscribeRequest(Header header, uint subscriptionId)
        {
            Header = header;
            SubscriptionId = subscriptionId;
        }

        public UnsubscribeRequest()
        {
            Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            SubscriptionId = 1;
        }
    }
}
