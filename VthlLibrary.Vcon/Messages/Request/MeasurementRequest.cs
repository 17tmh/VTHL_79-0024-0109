using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;
using System.Collections.Generic;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class MeasurementRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string MeasurementName { get; private set; }
        public bool PublicResponse { get; private set; }
        public List<ObjectMeasurementAccess> ObjectMeasurementAccessList { get; private set; }
        public List<BitMeasurementAccess> BitMeasurementAccessList { get; private set; }

        static MeasurementRequest()
        {
            MessageName = typeof(MeasurementRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("MeasurementName", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("PublicResponse", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ObjectMeasurementAccessList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(ObjectMeasurementAccess.GetParameterizedSchema(MessageDirection))),
                ("BitMeasurementAccessList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(BitMeasurementAccess.GetParameterizedSchema(MessageDirection)))
                )
                .Required("Header", "MeasurementName", "PublicResponse", "ObjectMeasurementAccessList", "BitMeasurementAccessList")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByVcon()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }

        [JsonConstructor]
        public MeasurementRequest(Header header, string measurementName, bool publicResponse, List<ObjectMeasurementAccess> objectMeasurementAccessList, List<BitMeasurementAccess> bitMeasurementAccessList)
        {
            Header = header;
            MeasurementName = measurementName;
            PublicResponse = publicResponse;
            ObjectMeasurementAccessList = objectMeasurementAccessList;
            BitMeasurementAccessList = bitMeasurementAccessList;
        }

        public MeasurementRequest(string sessionId, string measurementName, bool publicResponse, List<ObjectMeasurementAccess> objectMeasurementAccessList, List<BitMeasurementAccess> bitMeasurementAccessList)
            : this(new Header(MessageName, MessageDirection, sessionId), measurementName, publicResponse, objectMeasurementAccessList, bitMeasurementAccessList) { }


        public MeasurementRequest(string measurementName, bool publicResponse, List<ObjectMeasurementAccess> objectMeasurementAccessList, List<BitMeasurementAccess> bitMeasurementAccessList)
            : this(new Header(MessageName, MessageDirection), measurementName, publicResponse, objectMeasurementAccessList, bitMeasurementAccessList) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixToVcon}.{MessageName}";
        }
    }
}
