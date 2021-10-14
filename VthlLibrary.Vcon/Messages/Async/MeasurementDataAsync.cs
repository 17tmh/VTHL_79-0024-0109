using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Async
{
    public class MeasurementDataAsync : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string MeasurementName { get; private set; }
        public List<ObjectData> ObjectDataList { get; private set; }
        public List<BitData> BitDataList { get; private set; }

        [JsonConstructor]
        public MeasurementDataAsync(Header header, string measurementName, List<ObjectData> objectDataList, List<BitData> bitDataList)
        {
            Header = header;
            MeasurementName = measurementName;
            ObjectDataList = objectDataList;
            BitDataList = bitDataList;
        }

        public MeasurementDataAsync(string messageDirection, string sessionId, string measurementName, List<ObjectData> objectDataList, List<BitData> bitDataList)
            : this(new Header(MessageName, messageDirection, sessionId), measurementName, objectDataList, bitDataList) { }

        public MeasurementDataAsync(string messageDirection, string measurementName, List<ObjectData> objectDataList, List<BitData> bitDataList)
            : this(new Header(MessageName, messageDirection), measurementName, objectDataList, bitDataList) { }

        static MeasurementDataAsync()
        {
            MessageName = typeof(MeasurementDataAsync).Name;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, Header.DirectionFromVconToClient, Header.DirectionFromVconToListener)),
                ("MeasurementName", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("ObjectDataList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(ObjectData.GetParameterizedSchema(Header.DirectionFromVconToClient))),       // same result with: Header.DirectionFromVconToListener
                ("BitDataList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(BitData.GetParameterizedSchema(Header.DirectionFromVconToClient))) // same result with: Header.DirectionFromVconToListener
                )
                .Required("Header", "MeasurementName", "ObjectDataList", "BitDataList")
                .AdditionalProperties(false);
        }
    }
}
