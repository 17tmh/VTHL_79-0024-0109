using System;
using System.Text.Json.Serialization;
using Json.Schema;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class Header : ICloneable
    {
        public const string ProviderVthl = "VTHL";
        public const string DirectionFromVconToClient = "FromVconToClient";
        public const string DirectionFromClientToVcon = "FromClientToVcon";
        public const string DirectionFromVconToListener = "FromVconToListener";
        public const string DefaultSessionId = "ReplaceMe";

        public string Provider { get; private set; }
        public string Type { get; private set; }
        public string Direction { get; private set; }
        public string SessionId { get; private set; }

        public static JsonSchema GetParameterizedSchema(string type, string direction)
        {
            JsonSchema directionSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Const(direction);
            return GetSchemaByDirectionSchema(type, directionSchema);
        }

        public static JsonSchema GetParameterizedSchema(string type, string direction1, string direction2)
        {
            JsonSchema directionSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Enum(direction1, direction2);
            return GetSchemaByDirectionSchema(type, directionSchema);
        }

        private static JsonSchema GetSchemaByDirectionSchema(string type, JsonSchema directionSchema)
        {
            return new JsonSchemaBuilder()
                 .Type(SchemaValueType.Object)
                 .Properties(
                 ("Provider", new JsonSchemaBuilder().Type(SchemaValueType.String).Const(ProviderVthl)),
                 ("Type", new JsonSchemaBuilder().Type(SchemaValueType.String).Const(type)),
                 ("Direction", directionSchema),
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
            : this(ProviderVthl, type, direction, DefaultSessionId) { }

        public void SetSessionId(string sessionId)
        {
            SessionId = sessionId;
        }

        public object Clone()
        {
            // 2022-05-20: Calling Clone() on a string just returns a reference to the same string!
            // Because of the immutability of strings, this is no problem.
            // This line is identical to the one below:
            // return new Header(Provider, Type, Direction, SessionId);
            return new Header((string)Provider.Clone(), (string)Type.Clone(), (string)Direction.Clone(), (string)SessionId.Clone());
        }
    }
}
