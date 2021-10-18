using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Response
{
    public class MeasurementResponse : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public bool Successful { get; private set; }
        public string ErrorMessage { get; private set; }
        public string MeasurementId { get; private set; }

        static MeasurementResponse()
        {
            MessageName = typeof(MeasurementResponse).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("Successful", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ErrorMessage", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("MeasurementId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("Header", "Successful", "ErrorMessage", "MeasurementId")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public MeasurementResponse(Header header, bool successful, string errorMessage, string measurementId)
        {
            Header = header;
            Successful = successful;
            ErrorMessage = errorMessage;
            MeasurementId = measurementId;
        }

        public MeasurementResponse(string sessionId, bool successful, string errorMessage, string measurementId)
            : this(new Header(MessageName, MessageDirection, sessionId), successful, errorMessage, measurementId) { }

        public MeasurementResponse(bool successful, string errorMessage, string measurementId)
            : this(new Header(MessageName, MessageDirection), successful, errorMessage, measurementId) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }
    }
}
