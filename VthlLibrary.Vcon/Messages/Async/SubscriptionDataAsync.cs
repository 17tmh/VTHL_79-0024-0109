using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages.Async
{
    public class SubscriptionDataAsync : IVconMessage, ICloneable
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public List<ObjectDataPlusSubscriptionId> ObjectDataPlusSubscriptionIdList { get; private set; }
        public List<BitDataPlusSubscriptionId> BitDataPlusSubscriptionIdList { get; private set; }

        static SubscriptionDataAsync()
        {
            MessageName = typeof(SubscriptionDataAsync).Name;
            MessageDirection = Header.DirectionFromVconToClient;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetParameterizedSchema(MessageName, MessageDirection)),
                ("ObjectDataPlusSubscriptionIdList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(ObjectDataPlusSubscriptionId.GetParameterizedSchema(MessageDirection))),
                ("BitDataPlusSubscriptionIdList", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(BitDataPlusSubscriptionId.GetParameterizedSchema(MessageDirection)))
                )
                .Required("Header", "ObjectDataPlusSubscriptionIdList", "BitDataPlusSubscriptionIdList")
                .AdditionalProperties(false);
        }

        public static string GetRountingKeyForQueueBindingByClient(string sessionId)
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{sessionId}.{MessageName}";
        }

        [JsonConstructor]
        public SubscriptionDataAsync(Header header, List<ObjectDataPlusSubscriptionId> objectDataPlusSubscriptionIdList, List<BitDataPlusSubscriptionId> bitDataPlusSubscriptionIdList)
        {
            Header = header;
            ObjectDataPlusSubscriptionIdList = objectDataPlusSubscriptionIdList;
            BitDataPlusSubscriptionIdList = bitDataPlusSubscriptionIdList;
        }

        public SubscriptionDataAsync(string sessionId, List<ObjectDataPlusSubscriptionId> objectDataPlusSubscriptionIdList, List<BitDataPlusSubscriptionId> bitDataPlusSubscriptionIdList)
            : this(new Header(MessageName, MessageDirection, sessionId), objectDataPlusSubscriptionIdList, bitDataPlusSubscriptionIdList) { }

        public SubscriptionDataAsync(List<ObjectDataPlusSubscriptionId> objectDataPlusSubscriptionIdList, List<BitDataPlusSubscriptionId> bitDataPlusSubscriptionIdList)
            : this(new Header(MessageName, MessageDirection), objectDataPlusSubscriptionIdList, bitDataPlusSubscriptionIdList) { }

        public string GetRountingKeyForSending()
        {
            return $"{VconBase.RoutingKeyPrefixFromVcon}.{Header.SessionId}.{MessageName}";
        }

        public object Clone()
        {
            List<ObjectDataPlusSubscriptionId> newObjectDataPlusSubscriptionIdList = new List<ObjectDataPlusSubscriptionId>();
            foreach (var item in ObjectDataPlusSubscriptionIdList)
            {
                newObjectDataPlusSubscriptionIdList.Add((ObjectDataPlusSubscriptionId)item.Clone());
            }

            List<BitDataPlusSubscriptionId> newBitDataPlusSubscriptionIdList = new List<BitDataPlusSubscriptionId>();
            foreach (var item in BitDataPlusSubscriptionIdList)
            {
                newBitDataPlusSubscriptionIdList.Add((BitDataPlusSubscriptionId)item.Clone());
            }

            return new SubscriptionDataAsync((Header)Header.Clone(), newObjectDataPlusSubscriptionIdList, newBitDataPlusSubscriptionIdList);
        }
    }
}