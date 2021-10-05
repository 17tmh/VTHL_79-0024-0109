using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class  UnsubscribeResponse : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public bool Successful { get; set; }
        [Required]
        public string ErrorMessage { get; set; }
        [Required]
        public UInt32 OldSubscriptionId { get; set; }

        [JsonConstructor]
        public UnsubscribeResponse(Header header, bool successful, string errorMessage, uint oldSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            OldSubscriptionId = oldSubscriptionId;
        }

        public UnsubscribeResponse(string sessionId, bool successful, string errorMessage, uint oldSubscriptionId)
        {
            Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
            Successful = successful;
            ErrorMessage = errorMessage;
            OldSubscriptionId = oldSubscriptionId;
        }
    }
}
