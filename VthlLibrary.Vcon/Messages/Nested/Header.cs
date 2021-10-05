using Json.Schema;
using Json.Schema.Generation;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class Header
    {
        public const string ProviderVthl = "VTHL";
        public const string DirectionFromVconToClient = "FromVconToClient";
        public const string DirectionFromClientToVcon = "FromClientToVcon";
        public const string DirectionFromVconToListener = "FromVconToListener";
        public const string SessionIdDefault = "SessionIdDefault";

        public string Provider { get; private set; }
        public string Type { get; private set; }
        public string Direction { get; private set; }
        public string SessionId { get; private set; }

        public static JsonSchema GetAdaptedSchema(string type, string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("Provider", new JsonSchemaBuilder().Type(SchemaValueType.String).Const(ProviderVthl)),
                ("Type", new JsonSchemaBuilder().Type(SchemaValueType.String).Const(type)),
                ("Direction", new JsonSchemaBuilder().Type(SchemaValueType.String).Const(direction)),
                ("SessionId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("Provider", "Type", "Direction", "SessionId")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public Header(string provider, string type, string direction, string sessionId)
        {
            Provider = provider;
            Type = type;
            Direction = direction;
            SessionId = sessionId;
        }

        public Header(string type, string direction, string sessionId)
            : this(ProviderVthl, type, direction, sessionId) { }

        public Header(string type, string direction)
            : this(ProviderVthl, type, direction, SessionIdDefault) { }

        public void SetSessionId(string sessionId)
        {
            SessionId = sessionId;
        }
    }
}
