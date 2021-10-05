using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class SubscribeResponse : IVconMessage
    {
        //// Common header
        //[Required]
        //public Header Header { get; set; }

        //// Message-specific data
        //[Required]
        //public bool Successful { get; set; }
        //[Required]
        //public string ErrorMessage { get; set; }
        //[Required]
        //public UInt32 NewSubscriptionId { get; set; }

        //[JsonConstructor]
        //public SubscribeResponse(Header header, bool successful, string errorMessage, uint newSubscriptionId)
        //{
        //    Header = header;
        //    Successful = successful;
        //    ErrorMessage = errorMessage;
        //    NewSubscriptionId = newSubscriptionId;
        //}

        //public SubscribeResponse(string sessionId, bool successful, string errorMessage, uint newSubscriptionId)
        //{
        //    Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
        //    Successful = successful;
        //    ErrorMessage = errorMessage;
        //    NewSubscriptionId = newSubscriptionId;
        //}

        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public bool Successful { get; private set; }
        public string ErrorMessage { get; private set; }
        public UInt32 NewSubscriptionId { get; private set; }

        static SubscribeResponse()
        {
            MessageName = typeof(SubscribeResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("Successful", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ErrorMessage", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("NewSubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "Successful", "ErrorMessage", "NewSubscriptionId")
                .AdditionalProperties(false);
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
    }

}
