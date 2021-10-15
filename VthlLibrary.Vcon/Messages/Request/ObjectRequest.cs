using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class ObjectRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public ObjectAccess ObjectAccess { get; private set; }

        static ObjectRequest()
        {
            MessageName = typeof(ObjectRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "ObjectAccess")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public ObjectRequest(Header header, ObjectAccess objectAccess)
        {
            Header = header;
            ObjectAccess = objectAccess;
        }

        public ObjectRequest(string sessionId, ObjectAccess objectAccess)
            : this(new Header(MessageName, MessageDirection, sessionId), objectAccess) { }

        public ObjectRequest(ObjectAccess objectAccess)
            : this(new Header(MessageName, MessageDirection), objectAccess) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
