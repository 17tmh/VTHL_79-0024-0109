using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class BitResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public BitData BitData { get; private set; }

        [JsonConstructor]
        public BitResponse(Header header, BitData bitData)
        {
            Header = header;
            BitData = bitData;
        }

        static BitResponse()
        {
            MessageName = typeof(BitResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("BitData", BitData.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "BitData")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        public BitResponse(string sessionId, BitData bitData)
            : this(new Header(MessageName, MessageDirection, sessionId), bitData) { }

        public BitResponse(BitData bitData)
            : this(new Header(MessageName, MessageDirection), bitData) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
