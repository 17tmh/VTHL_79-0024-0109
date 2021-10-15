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
        // MessageDirection is either
        // Header.DirectionFromVconToClient   or
        // Header.DirectionFromVconToListener
        // So there's no static field!
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string MeasurementName { get; private set; }
        public List<ObjectData> ObjectDataList { get; private set; }
        public List<BitData> BitDataList { get; private set; }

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

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        public static string GetRountingKeyForQueueBindingByListener(string measurementName)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{VconBase.RoutingKeyToListener}.{measurementName}.{MessageName}";
        }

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

        public string GetRountingKeyForSending()
        {
            if (Header.Direction == Header.DirectionFromVconToClient)
            {
                return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
            }
            else if (Header.Direction == Header.DirectionFromVconToListener)
            {
                return $"{VconBase.RoutingKeyPrefixFromVcon}.{VconBase.RoutingKeyToListener}.{MeasurementName}.{MessageName}";
            }
            else
            {
                throw new Exception();
            }
        }


    }
}
