using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class BitSubscribeRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public BitSubscribeAccess BitSubscribeAccess { get; private set; }

        static BitSubscribeRequest()
        {
            MessageName = typeof(BitSubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("BitSubscribeAccess", BitSubscribeAccess.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "BitSubscribeAccess")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public BitSubscribeRequest(Header header, BitSubscribeAccess bitSubscribeAccess)
        {
            Header = header;
            BitSubscribeAccess = bitSubscribeAccess;
        }

        public BitSubscribeRequest(string sessionId, BitSubscribeAccess bitSubscribeAccess)
            : this(new Header(MessageName, MessageDirection, sessionId), bitSubscribeAccess) { }

        public BitSubscribeRequest(BitSubscribeAccess bitSubscribeAccess)
            : this(new Header(MessageName, MessageDirection), bitSubscribeAccess) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
