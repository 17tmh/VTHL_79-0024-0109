using Json.Schema.Generation;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class ControlAndStatusRequest : IVconMessage
    {
        [Required]
        public Header Header { get; set; }

        [Required]
        public bool RequestStatus { get; set; }

        [JsonConstructor]
        public ControlAndStatusRequest(Header header, bool requestStatus)
        {
            Header = header;
            RequestStatus = requestStatus;
        }

        public ControlAndStatusRequest()
        {
            Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
            RequestStatus = true;
        }

    }
}
