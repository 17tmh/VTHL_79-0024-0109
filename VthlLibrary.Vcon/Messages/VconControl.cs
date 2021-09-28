using Json.Schema.Generation;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconControl : IVconMessage
    {
        // Common header
        //[JsonProperty(Required = Required.Always, Order = 1)]
        [Required]
        public VconHeader Header { get; set; }

        // Message-specific data
        //[JsonProperty(Required = Required.Always, Order = 2)]
        [Required]
        public bool RequestStatus { get; set; }

        [JsonConstructor]
        public VconControl(VconHeader header, bool requestStatus)
        {
            Header = header;
            RequestStatus = requestStatus;
        }

        public VconControl()
        {
            Header = new VconHeader("Control", VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            RequestStatus = true;
        }
    }
}
