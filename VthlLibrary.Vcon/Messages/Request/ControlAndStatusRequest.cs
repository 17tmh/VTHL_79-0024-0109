using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class ControlAndStatusRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        // Status of Client
        public string ClientVersion { get; private set; }
        // Control for VCON
        public bool SetSubscriptionDataAsyncPeriode { get; private set; }
        public UInt32 NewSubscriptionDataAsyncPeriode { get; private set; }

        static ControlAndStatusRequest()
        {
            MessageName = typeof(ControlAndStatusRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("ClientVersion", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("SetSubscriptionDataAsyncPeriode", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("NewSubscriptionDataAsyncPeriode", new JsonSchemaBuilder().Type(SchemaValueType.Integer))
                )
                .Required("Header", "ClientVersion", "SetSubscriptionDataAsyncPeriode", "NewSubscriptionDataAsyncPeriode")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public ControlAndStatusRequest(Header header, string clientVersion, bool setSubscriptionDataAsyncPeriode, UInt32 newSubscriptionDataAsyncPeriode)
        {
            Header = header;
            ClientVersion = clientVersion;
            SetSubscriptionDataAsyncPeriode = setSubscriptionDataAsyncPeriode;
            NewSubscriptionDataAsyncPeriode = newSubscriptionDataAsyncPeriode;
        }

        public ControlAndStatusRequest(string sessionId, string clientVersion, bool setSubscriptionDataAsyncPeriode, UInt32 newSubscriptionDataAsyncPeriode)
            : this(new Header(MessageName, MessageDirection, sessionId), clientVersion, setSubscriptionDataAsyncPeriode, newSubscriptionDataAsyncPeriode) { }

        public ControlAndStatusRequest(string clientVersion, bool setSubscriptionDataAsyncPeriode, UInt32 newSubscriptionDataAsyncPeriode)
            : this(new Header(MessageName, MessageDirection), clientVersion, setSubscriptionDataAsyncPeriode, newSubscriptionDataAsyncPeriode) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
