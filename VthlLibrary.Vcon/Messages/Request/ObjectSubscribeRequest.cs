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
        public ObjectSubcribeAccess ObjectSubcribeAccess { get; private set; }

        [JsonConstructor]
        public ObjectSubscribeRequest(Header header, ObjectSubcribeAccess objectSubcribeAccess)
        {
            Header = header;
            ObjectSubcribeAccess = objectSubcribeAccess;
        }

        public ObjectSubscribeRequest(string sessionId, ObjectSubcribeAccess objectSubcribeAccess)
            : this(new Header(MessageName, MessageDirection, sessionId), objectSubcribeAccess) { }

        public ObjectSubscribeRequest(ObjectSubcribeAccess objectSubcribeAccess)
            : this(new Header(MessageName, MessageDirection), objectSubcribeAccess) { }

        static ObjectSubscribeRequest()
        {
            MessageName = typeof(ObjectSubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("ObjectSubcribeAccess", ObjectSubcribeAccess.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "ObjectSubcribeAccess")
                .AdditionalProperties(false);
        }
    }
}
