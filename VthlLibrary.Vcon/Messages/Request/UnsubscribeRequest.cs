using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class  UnsubscribeRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string SubscriptionId { get; private set; }

        static UnsubscribeRequest()
        {
            MessageName = typeof(UnsubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("Header", "SubscriptionId")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public UnsubscribeRequest(Header header, string subscriptionId)
        {
            Header = header;
            SubscriptionId = subscriptionId;
        }

        public UnsubscribeRequest(string sessionId, string subscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), subscriptionId) { }

        public UnsubscribeRequest(string subscriptionId)
            : this(new Header(MessageName, MessageDirection), subscriptionId) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
