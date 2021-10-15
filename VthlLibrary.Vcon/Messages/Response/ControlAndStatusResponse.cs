using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response

{
    public class ControlAndStatusResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string Version { get; private set; }
        public List<uint> SubscriptionList { get; private set; }

        static ControlAndStatusResponse()
        {
            MessageName = typeof(ControlAndStatusResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{typeof(ControlAndStatusResponse).Name}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("Version", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("SubscriptionList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).UniqueItems(true))
                )
                .Required("Header", "Version", "SubscriptionList")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public ControlAndStatusResponse(Header header, string version, List<uint> subscriptionList)
        {
            Header = header;
            Version = version;
            SubscriptionList = subscriptionList;
        }

        public ControlAndStatusResponse(string sessionId, string version, List<uint> subscriptionList)
            : this(new Header(MessageName, MessageDirection, sessionId), version, subscriptionList) { }

        public ControlAndStatusResponse(string version, List<uint> subscriptionList)
            : this(new Header(MessageName, MessageDirection), version, subscriptionList) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
