using Json.Schema;
using Json.Schema.Generation;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class ControlAndStatusRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        //[Required]
        //public Header Header { get; set; }

        //[Required]
        //public bool RequestStatus { get; set; }

        public Header Header { get; private set; }
        public bool ReturnVersion { get; private set; }
        public bool ReturnSubscriptionList { get; private set; }
        public int SubscriptionDataAsyncPeriode { get; private set; }

        static ControlAndStatusRequest()
        {
            MessageName = typeof(ControlAndStatusRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("ReturnVersion", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ReturnSubscriptionList", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("SubscriptionDataAsyncPeriode", new JsonSchemaBuilder().Type(SchemaValueType.Integer))
                )
                .Required("Header", "ReturnVersion", "ReturnSubscriptionList", "SubscriptionDataAsyncPeriode")
                .AdditionalProperties(false);
        }

        //[JsonConstructor]
        //public ControlAndStatusRequest(Header header, bool requestStatus)
        //{
        //    Header = header;
        //    RequestStatus = requestStatus;
        //}

        //public ControlAndStatusRequest()
        //{
        //    Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
        //    RequestStatus = true;
        //}

        [JsonConstructor]
        public ControlAndStatusRequest(Header header, bool returnVersion, bool returnSubscriptionList, int subscriptionDataAsyncPeriode)
        {
            Header = header;
            ReturnVersion = returnVersion;
            ReturnSubscriptionList = returnSubscriptionList;
            SubscriptionDataAsyncPeriode = subscriptionDataAsyncPeriode;
        }

        public ControlAndStatusRequest(string sessionId, bool returnVersion, bool returnSubscriptionList, int subscriptionDataAsyncPeriode)
            : this(new Header(MessageName, MessageDirection, sessionId), returnVersion, returnSubscriptionList, subscriptionDataAsyncPeriode) { }

        public ControlAndStatusRequest(bool returnVersion, bool returnSubscriptionList, int subscriptionDataAsyncPeriode)
            : this(new Header(MessageName, MessageDirection), returnVersion, returnSubscriptionList, subscriptionDataAsyncPeriode) { }

    }
}
