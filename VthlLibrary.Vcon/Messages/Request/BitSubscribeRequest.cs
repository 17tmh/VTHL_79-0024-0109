using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class BitSubscribeRequest
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public BitAccess BitAccess { get; private set; }
        public UInt32 Period { get; private set; }

        static BitSubscribeRequest()
        {
            MessageName = typeof(BitSubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("BitAccess", BitAccess.GetAdaptedSchema(MessageDirection)),
                ("Period", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "BitAccess", "Period")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public BitSubscribeRequest(Header header, BitAccess bitAccess, UInt32 period)
        {
            Header = header;
            BitAccess = bitAccess;
            Period = period;
        }

        public BitSubscribeRequest(string sessionId, BitAccess bitAccess, UInt32 period)
            : this(new Header(MessageName, MessageDirection, sessionId), bitAccess, period) { }

        public BitSubscribeRequest(BitAccess bitAccess, UInt32 period)
            : this(new Header(MessageName, MessageDirection), bitAccess, period) { }
    }
}
