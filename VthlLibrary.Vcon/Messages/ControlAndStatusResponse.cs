using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages

{
    public class ControlAndStatusResponse : IVconMessage
    {
        // Common header
        [Required]
        public Header Header { get; set; }

        // Message-specific data
        [Required]
        public string VconVersion { get; set; }
        [Required]
        public List<UInt32> SubscriptionIdList { get; set; }

        [JsonConstructor]
        public ControlAndStatusResponse(Header header, string vconVersion, List<uint> subscriptionIdList)
        {
            Header = header;
            VconVersion = vconVersion;
            SubscriptionIdList = subscriptionIdList;
        }

        public ControlAndStatusResponse(string sessionId, string vconVersion, List<UInt32> subscriptionIdList)
        {
            Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
            VconVersion = vconVersion;
            SubscriptionIdList = subscriptionIdList;
        }
    }
}
