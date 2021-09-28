using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class  VconUnsubscribeResponse : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public bool Successful { get; set; }
        [Required]
        public string ErrorMessage { get; set; }
        [Required]
        public UInt32 OldSubscriptionId { get; set; }

        [JsonConstructor]
        public VconUnsubscribeResponse(VconHeader header, bool successful, string errorMessage, uint oldSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            OldSubscriptionId = oldSubscriptionId;
        }

        public VconUnsubscribeResponse(string sessionId, bool successful, string errorMessage, uint oldSubscriptionId)
        {
            Header = new VconHeader("UnsubscribeResponse", VconBase.VconToClient, sessionId);
            Successful = successful;
            ErrorMessage = errorMessage;
            OldSubscriptionId = oldSubscriptionId;
        }
    }
}
