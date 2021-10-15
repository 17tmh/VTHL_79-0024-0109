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
        public ObjectData ObjectData { get; private set; }

        [JsonConstructor]
        public ObjectResponse(Header header, ObjectData objectData)
        {
            Header = header;
            ObjectData = objectData;
        }

        static ObjectResponse()
        {
            MessageName = typeof(ObjectResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("ObjectData", ObjectData.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "ObjectData")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        public ObjectResponse(string sessionId, ObjectData objectData)
            : this(new Header(MessageName, MessageDirection, sessionId), objectData) { }

        public ObjectResponse(ObjectData objectData)
            : this(new Header(MessageName, MessageDirection), objectData) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
