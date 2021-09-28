using Json.Schema.Generation;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages
{
    public class VconHeader
    {
        [Required]
        public string Owner { get; private set; }
        [Required]
        public string Is_a { get; private set; }
        [Required]
        public string Type { get; private set; }
        [Required]
        public string Direction { get; private set; }
        [Required]
        public string SessionId { get; private set; }

        [JsonConstructor]
        public VconHeader(string owner, string is_a, string type, string direction, string sessionId)
        {
            Owner = owner;
            Is_a = is_a;
            Type = type;
            Direction = direction;
            SessionId = sessionId;
        }

        public VconHeader(string type, string direction, string sessionId)
        {
            Owner = VconBase.Owner;
            Is_a = VconBase.IsA;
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
