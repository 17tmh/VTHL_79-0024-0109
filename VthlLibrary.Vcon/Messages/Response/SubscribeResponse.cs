using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class SubscribeResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public bool Successful { get; private set; }
        public string ErrorMessage { get; private set; }
        public string SubscriptionId { get; private set; }

        static SubscribeResponse()
        {
            MessageName = typeof(SubscribeResponse).Name;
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
        public SubscribeResponse(Header header, bool successful, string errorMessage, string subscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            SubscriptionId = subscriptionId;
        }                    

        public SubscribeResponse(string sessionId, bool successful, string errorMessage, string subscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), successful, errorMessage, subscriptionId) { }

        public SubscribeResponse(bool successful, string errorMessage, string subscriptionId)
            : this(new Header(MessageName, MessageDirection), successful, errorMessage, subscriptionId) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }

}
