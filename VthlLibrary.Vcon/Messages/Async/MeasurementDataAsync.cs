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
    public class MeasurementDataAsync : IVconMessage, ICloneable
    {
        public static readonly string MessageName;
        // MessageDirection is either
        // Header.DirectionFromVconToClient   or
        // Header.DirectionFromVconToListener
        // So there's no static field!
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public string MeasurementId { get; private set; }
        public Int64 Timestamp { get; private set; }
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
                ("MeasurementId", new JsonSchemaBuilder().Type(SchemaValueType.String)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Int64.MinValue).Maximum(Int64.MaxValue)),
                ("ObjectDataList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(ObjectData.GetParameterizedSchema(Header.DirectionFromVconToClient))),       // same result with: Header.DirectionFromVconToListener
                ("BitDataList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(BitData.GetParameterizedSchema(Header.DirectionFromVconToClient))) // same result with: Header.DirectionFromVconToListener
                )
                .Required("Header", "MeasurementId", "Timestamp", "ObjectDataList", "BitDataList")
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
        public MeasurementDataAsync(Header header, string measurementId, Int64 timestamp, List<ObjectData> objectDataList, List<BitData> bitDataList)
        {
            Header = header;
            MeasurementId = measurementId;
            Timestamp = timestamp;
            ObjectDataList = objectDataList;
            BitDataList = bitDataList;
        }

        public MeasurementDataAsync(string messageDirection, string sessionId, string measurementId, Int64 timestamp, List<ObjectData> objectDataList, List<BitData> bitDataList)
            : this(new Header(MessageName, messageDirection, sessionId), measurementId, timestamp, objectDataList, bitDataList) { }

        public MeasurementDataAsync(string messageDirection, string measurementId, Int64 timestamp, List<ObjectData> objectDataList, List<BitData> bitDataList)
            : this(new Header(MessageName, messageDirection), measurementId, timestamp, objectDataList, bitDataList) { }

        public string GetRountingKeyForSending()
        {
            if (Header.Direction == Header.DirectionFromVconToClient)
            {
                return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
            }
            else if (Header.Direction == Header.DirectionFromVconToListener)
            {
                return $"{VconBase.RoutingKeyPrefixFromVcon}.{VconBase.RoutingKeyToListener}.{MeasurementId}.{MessageName}";
            }
            else
            {
                throw new Exception();
            }
        }

        public object Clone()
        {
            List<ObjectData> newObjectDataList = new List<ObjectData>();
            foreach (var item in ObjectDataList)
            {
                newObjectDataList.Add((ObjectData)item.Clone());
            }

            List<BitData> newBitDataList = new List<BitData>();
            foreach (var item in BitDataList)
            {
                newBitDataList.Add((BitData)item.Clone());
            }

            return new MeasurementDataAsync((Header)Header.Clone(), (string)MeasurementId.Clone(), Timestamp, newObjectDataList, newBitDataList);
        }
    }
}
