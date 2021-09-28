using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages

{
    public class VconStatus : IVconMessage
    {
        // Common header
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        [Required]
        public string VconVersion { get; set; }
        [Required]
        public List<UInt32> SubscriptionIdList { get; set; }

        [JsonConstructor]
        public VconStatus(VconHeader header, string vconVersion, List<uint> subscriptionIdList)
        {
            Header = header;
            VconVersion = vconVersion;
            SubscriptionIdList = subscriptionIdList;
        }

        public VconStatus(string sessionId, string vconVersion, List<UInt32> subscriptionIdList)
        {
            Header = new VconHeader("VconStatus", VconBase.VconToClient, sessionId);
            VconVersion = vconVersion;
            SubscriptionIdList = subscriptionIdList;
        }
    }
}
