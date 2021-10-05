using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class  UnsubscribeResponse : IVconMessage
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
        //public UInt32 OldSubscriptionId { get; set; }

        //[JsonConstructor]
        //public UnsubscribeResponse(Header header, bool successful, string errorMessage, uint oldSubscriptionId)
        //{
        //    Header = header;
        //    Successful = successful;
        //    ErrorMessage = errorMessage;
        //    OldSubscriptionId = oldSubscriptionId;
        //}

        //public UnsubscribeResponse(string sessionId, bool successful, string errorMessage, uint oldSubscriptionId)
        //{
        //    Header = new Header(GetType().Name, VconBase.VconToClient, sessionId);
        //    Successful = successful;
        //    ErrorMessage = errorMessage;
        //    OldSubscriptionId = oldSubscriptionId;
        //}

        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public bool Successful { get; private set; }
        public string ErrorMessage { get; private set; }
        public UInt32 OldSubscriptionId { get; private set; }

        static UnsubscribeResponse()
        {
            MessageName = typeof(UnsubscribeResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("Successful", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ErrorMessage", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("OldSubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("Header", "Successful", "ErrorMessage", "OldSubscriptionId")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public UnsubscribeResponse(Header header, bool successful, string errorMessage, UInt32 oldSubscriptionId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            OldSubscriptionId = oldSubscriptionId;
        }

        public UnsubscribeResponse(string sessionId, bool successful, string errorMessage, UInt32 oldSubscriptionId)
            : this(new Header(MessageName, MessageDirection, sessionId), successful, errorMessage, oldSubscriptionId) { }

        public UnsubscribeResponse(bool successful, string errorMessage, UInt32 oldSubscriptionId)
            : this(new Header(MessageName, MessageDirection), successful, errorMessage, oldSubscriptionId) { }
    }
}
