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
        public UInt32 NewSubscriptionId { get; private set; } //work with string here!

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
                ("NewSubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "Successful", "ErrorMessage", "NewSubscriptionId")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public SubscribeResponse(Header header, bool successful, string errorMessage, uint newSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            NewSubscriptionId = newSubscriptionId;
        }

        public SubscribeResponse(string sessionId, bool successful, string errorMessage, uint newSubscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), successful, errorMessage, newSubscriptionId) { }

        public SubscribeResponse(bool successful, string errorMessage, uint newSubscriptionId)
            : this(new Header(MessageName, MessageDirection), successful, errorMessage, newSubscriptionId) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }

}
