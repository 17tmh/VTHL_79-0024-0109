using Json.Schema;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;
using System.Collections.Generic;

namespace VthlLibrary.Vcon.Messages.Request
{
    public class MeasurementRequest
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string MeasurementName { get; private set; }
        public bool PublicResponse { get; private set; }
        public List<ObjectAccessMeasurement> ObjectList { get; private set; }
        public List<BitAccessMeasurement> BitList { get; private set; }

        static MeasurementRequest()
        {
            MessageName = typeof(MeasurementRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("MeasurementName", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("PublicResponse", new JsonSchemaBuilder().Type(SchemaValueType.Boolean)),
                ("ObjectList", new JsonSchemaBuilder().Type(SchemaValueType.Array)),
                ("BitList", new JsonSchemaBuilder().Type(SchemaValueType.Array))
                )
                .Required("Header", "MeasurementName", "PublicResponse", "ObjectList", "BitList")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public MeasurementRequest(Header header, string measurementName, bool publicResponse, List<ObjectAccessMeasurement> objectList, List<BitAccessMeasurement> bitList)
        {
            Header = header;
            MeasurementName = measurementName;
            PublicResponse = publicResponse;
            ObjectList = objectList;
            BitList = bitList;
        }

        public MeasurementRequest(string sessionId, string measurementName, bool publicResponse, List<ObjectAccessMeasurement> objectList, List<BitAccessMeasurement> bitList)
            : this(new Header(MessageName, MessageDirection, sessionId), measurementName, publicResponse, objectList, bitList) { }

        public MeasurementRequest(string measurementName, bool publicResponse, List<ObjectAccessMeasurement> objectList, List<BitAccessMeasurement> bitList)
            : this(new Header(MessageName, MessageDirection), measurementName, publicResponse, objectList, bitList) { }
    }
}
