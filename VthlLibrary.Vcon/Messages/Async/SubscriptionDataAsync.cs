using Json.Schema;
using Json.Schema.Generation;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Async
{
    public class SubscriptionDataAsync : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public List<ObjectDataPlusSubscriptionId> Data { get; private set; }

        static SubscriptionDataAsync()
        {
            MessageName = typeof(SubscriptionDataAsync).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("Data", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(ObjectDataPlusSubscriptionId.GetAdaptedSchema(MessageDirection)))
                )
                .Required("Header", "Data")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public SubscriptionDataAsync(Header header, List<ObjectDataPlusSubscriptionId> data)
        {
            Header = header;
            Data = data;
        }

        public SubscriptionDataAsync(string sessionId, List<ObjectDataPlusSubscriptionId> data)
            : this(new Header(MessageName, MessageDirection, sessionId), data) { }

        public SubscriptionDataAsync(List<ObjectDataPlusSubscriptionId> data)
            : this(new Header(MessageName, MessageDirection), data) { }

    }
}