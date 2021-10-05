using Json.Schema.Generation;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class Header
    {
        [Required]
        public string Provider { get; private set; }
        [Required]
        public string Type { get; private set; }
        [Required]
        public string Direction { get; private set; }
        [Required]
        public string SessionId { get; private set; }

        [JsonConstructor]
        public Header(string provider, string type, string direction, string sessionId)
        {
            Provider = provider;
            Type = type;
            Direction = direction;
            SessionId = sessionId;
        }

        public Header(string type, string direction, string sessionId)
        {
            Provider = VconBase.Provider;
            Type = type;
            Direction = direction;
            SessionId = sessionId;
        }

        public void SetSessionId(string sessionId)
        {
            SessionId = sessionId;
        }
    }
}
