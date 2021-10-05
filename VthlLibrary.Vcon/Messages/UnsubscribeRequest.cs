using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class  UnsubscribeRequest : IVconMessage
    {
        //// Common header
        //[Required]
        //public Header Header { get; set; }

        //// Message-specific data
        //[Required]
        //public UInt32 SubscriptionId { get; set; }

        //[JsonConstructor]
        //public UnsubscribeRequest(Header header, uint subscriptionId)
        //{
        //    Header = header;
        //    SubscriptionId = subscriptionId;
        //}

        //public UnsubscribeRequest()
        //{
        //    Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
        //    SubscriptionId = 1;
        //}

        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public UInt32 SubscriptionId { get; private set; }

        static UnsubscribeRequest()
        {
            MessageName = typeof(UnsubscribeRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "SubscriptionId")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public UnsubscribeRequest(Header header, UInt32 subscriptionId)
        {
            Header = header;
            SubscriptionId = subscriptionId;
        }

        public UnsubscribeRequest(string sessionId, UInt32 subscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), subscriptionId) { }

        public UnsubscribeRequest(UInt32 subscriptionId)
            : this(new Header(MessageName, MessageDirection), subscriptionId) { }
    }
}
