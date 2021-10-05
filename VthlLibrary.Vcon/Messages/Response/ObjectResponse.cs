using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class ObjectResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public ObjectAccess ObjectAccess { get; private set; }
        public Int64 Timestamp { get; set; }

        static ObjectResponse()
        {
            MessageName = typeof(ObjectResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("ObjectAccess", ObjectAccess.GetAdaptedSchema(MessageDirection)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(0))
                )
                .Required("Header", "ObjectAccess", "Timestamp")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public ObjectResponse(Header header, ObjectAccess objectAccess, Int64 timestamp)
        {
            Header = header;
            ObjectAccess = objectAccess;
            Timestamp = timestamp;
        }

        public ObjectResponse(string sessionId, ObjectAccess objectAccess, Int64 timestamp)
            : this(new Header(MessageName, MessageDirection, sessionId), objectAccess, timestamp) { }

        public ObjectResponse(ObjectAccess objectAccess, Int64 timestamp)
            : this(new Header(MessageName, MessageDirection), objectAccess, timestamp) { }
    }
}
