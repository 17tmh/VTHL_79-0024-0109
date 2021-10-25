using Json.Schema;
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
        // Status of VCON
        public string VconVersion { get; private set; }
        public UInt32 SubscriptionDataAsyncPeriode { get; private set; }
        public List<string> AllSubscriptionIds { get; private set; }
        public List<string> YourSubscriptionIds { get; private set; }
        public List<string> AllMeasurementIds { get; private set; }
        public List<string> YourMeasurementIds { get; private set; }
        public List<string> PublicMeasurementIds { get; private set; }
        public UInt32 DelayInMs { get; private set; }
        // Control for Client
        // right now: none

        static ControlAndStatusResponse()
        {
            MessageName = typeof(ControlAndStatusResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{typeof(ControlAndStatusResponse).Name}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("VconVersion", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("SubscriptionDataAsyncPeriode", new JsonSchemaBuilder().Type(SchemaValueType.Integer)),
                ("AllSubscriptionIds", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.String))),
                ("YourSubscriptionIds", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.String))),
                ("AllMeasurementIds", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.String))),
                ("YourMeasurementIds", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.String))),
                ("PublicMeasurementIds", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.String))),
                ("DelayInMs", new JsonSchemaBuilder().Type(SchemaValueType.Integer))
                )
                .Required("Header", "VconVersion", "SubscriptionDataAsyncPeriode", "AllSubscriptionIds", "YourSubscriptionIds", "AllMeasurementIds", "YourMeasurementIds", "PublicMeasurementIds", "DelayInMs")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public ControlAndStatusResponse(Header header, string vconVersion, UInt32 subscriptionDataAsyncPeriode, List<string> allSubscriptionIds, List<string> yourSubscriptionIds, List<string> allMeasurementIds, List<string> yourMeasurementIds, List<string> publicMeasurementIds, UInt32 delayInMs)
        {
            Header = header;
            VconVersion = vconVersion;
            SubscriptionDataAsyncPeriode = subscriptionDataAsyncPeriode;
            AllSubscriptionIds = allSubscriptionIds;
            YourSubscriptionIds = yourSubscriptionIds;
            AllMeasurementIds = allMeasurementIds;
            YourMeasurementIds = yourMeasurementIds;
            PublicMeasurementIds = publicMeasurementIds;
            DelayInMs = delayInMs;
        }

        public ControlAndStatusResponse(string sessionId, string vconVersion, UInt32 subscriptionDataAsyncPeriode, List<string> allSubscriptionIds, List<string> yourSubscriptionIds, List<string> allMeasurementIds, List<string> yourMeasurementIds, List<string> publicMeasurementIds, UInt32 delayInMs)
            : this(new Header(MessageName, MessageDirection, sessionId), vconVersion, subscriptionDataAsyncPeriode, allSubscriptionIds, yourSubscriptionIds, allMeasurementIds, yourMeasurementIds, publicMeasurementIds, delayInMs) { }

        public ControlAndStatusResponse(string vconVersion, UInt32 subscriptionDataAsyncPeriode, List<string> allSubscriptionIds, List<string> yourSubscriptionIds, List<string> allMeasurementIds, List<string> yourMeasurementIds, List<string> publicMeasurementIds, UInt32 delayInMs)
            : this(new Header(MessageName, MessageDirection), vconVersion, subscriptionDataAsyncPeriode, allSubscriptionIds, yourSubscriptionIds, allMeasurementIds, yourMeasurementIds, publicMeasurementIds, delayInMs) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
