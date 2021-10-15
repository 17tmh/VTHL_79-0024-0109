using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class BitRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public BitAccess BitAccess { get; private set; }

        static BitRequest()
        {
            MessageName = typeof(BitRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("BitAccess", BitAccess.GetParameterizedSchema(MessageDirection))
                )
                .Required("Header", "BitAccess")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public BitRequest(Header header, BitAccess bitAccess)
        {
            Header = header;
            BitAccess = bitAccess;
        }

        public BitRequest(string sessionId, BitAccess bitAccess)
            : this(new Header(MessageName, MessageDirection, sessionId), bitAccess) { }

        public BitRequest(BitAccess bitAccess)
            : this(new Header(MessageName, MessageDirection), bitAccess) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
