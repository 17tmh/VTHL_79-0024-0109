using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class  UnsubscribeResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public bool Successful { get; private set; }
        public string ErrorMessage { get; private set; }
        public string SubscriptionId { get; private set; }

        static UnsubscribeResponse()
        {
            MessageName = typeof(UnsubscribeResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("Successful", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ErrorMessage", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("Header", "Successful", "ErrorMessage", "SubscriptionId")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public UnsubscribeResponse(Header header, bool successful, string errorMessage, string subscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            SubscriptionId = subscriptionId;
        }

        public UnsubscribeResponse(string sessionId, bool successful, string errorMessage, string subscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), successful, errorMessage, subscriptionId) { }

        public UnsubscribeResponse(bool successful, string errorMessage, string subscriptionId)
            : this(new Header(MessageName, MessageDirection), successful, errorMessage, subscriptionId) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
