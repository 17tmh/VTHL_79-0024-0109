using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconSubscribeResponse : IVconMessage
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
        public UInt32 NewSubscriptionId { get; set; }

        [JsonConstructor]
        public VconSubscribeResponse(VconHeader header, bool successful, string errorMessage, uint newSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            NewSubscriptionId = newSubscriptionId;
        }

        public VconSubscribeResponse(string sessionId, bool successful, string errorMessage, uint newSubscriptionId)
        {
            Header = new VconHeader("SubscribeResponse", VconBase.VconToClient, sessionId);
            Successful = successful;
            ErrorMessage = errorMessage;
            NewSubscriptionId = newSubscriptionId;
        }
    }

}
