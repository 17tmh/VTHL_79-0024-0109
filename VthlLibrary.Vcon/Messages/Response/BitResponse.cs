using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class BitResponse
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public BitAccess BitAccess { get; private set; }
        public Int64 Timestamp { get; set; }

        static BitResponse()
        {
            MessageName = typeof(BitResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{typeof(BitResponse).Name}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("BitAccess", BitAccess.GetAdaptedSchema(MessageDirection)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(0))
                )
                .Required("Header", "BitAccess", "Timestamp")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public BitResponse(Header header, BitAccess bitAccess, Int64 timestamp)
        {
            Header = header;
            BitAccess = bitAccess;
            Timestamp = timestamp;
        }

        public BitResponse(string sessionId, BitAccess bitAccess, Int64 timestamp)
            : this(new Header(MessageName, MessageDirection, sessionId), bitAccess, timestamp) { }

        public BitResponse(BitAccess bitAccess, Int64 timestamp)
            : this(new Header(MessageName, MessageDirection), bitAccess, timestamp) { }
    }
}
