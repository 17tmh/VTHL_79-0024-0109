using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class SubscribeResponse : IVconMessage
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
        public UInt32 NewSubscriptionId { get; set; }

        [JsonConstructor]
        public SubscribeResponse(Header header, bool successful, string errorMessage, uint newSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            NewSubscriptionId = newSubscriptionId;
        }

        public SubscribeResponse(string sessionId, bool successful, string errorMessage, uint newSubscriptionId)
        {
            Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
            Successful = successful;
            ErrorMessage = errorMessage;
            NewSubscriptionId = newSubscriptionId;
        }
    }

}
