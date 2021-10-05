using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages

{
    public class ControlAndStatusResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        //// Common header
        //[Required]
        //public Header Header { get; set; }

        //// Message-specific data
        //[Required]
        //public string VconVersion { get; set; }
        //[Required]
        //public List<UInt32> SubscriptionIdList { get; set; }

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
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("Version", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("SubscriptionList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).UniqueItems(true))
                )
                .Required("Header", "Version", "SubscriptionList")
                .AdditionalProperties(false);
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

        //[JsonConstructor]
        //public ControlAndStatusResponse(Header header, string vconVersion, List<uint> subscriptionIdList)
        //{
        //    Header = header;
        //    VconVersion = vconVersion;
        //    SubscriptionIdList = subscriptionIdList;
        //}

        //public ControlAndStatusResponse(string sessionId, string vconVersion, List<UInt32> subscriptionIdList)
        //{
        //    Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
        //    VconVersion = vconVersion;
        //    SubscriptionIdList = subscriptionIdList;
        //}
    }
}
