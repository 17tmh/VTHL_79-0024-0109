using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class  ObjectSubscribeRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public ObjectAccess ObjectAccess { get; private set; }
        public UInt32 Period { get; private set; }

        static ObjectSubscribeRequest()
        {
            MessageName = typeof(ObjectSubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("ObjectAccess", ObjectAccess.GetAdaptedSchema(MessageDirection)),
                ("Period", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "ObjectAccess", "Period")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public ObjectSubscribeRequest(Header header, ObjectAccess objectAccess, UInt32 period)
        {
            Header = header;
            ObjectAccess = objectAccess;
            Period = period;
        }

        public ObjectSubscribeRequest(string sessionId, ObjectAccess objectAccess, UInt32 period)
            : this(new Header(MessageName, MessageDirection, sessionId), objectAccess, period) { }

        public ObjectSubscribeRequest(ObjectAccess objectAccess, UInt32 period)
            : this(new Header(MessageName, MessageDirection), objectAccess, period) { }
    }
}
