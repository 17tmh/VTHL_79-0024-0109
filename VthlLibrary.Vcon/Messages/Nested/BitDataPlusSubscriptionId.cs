using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class BitDataPlusSubscriptionId: ICloneable
    {
        public BitAccess BitAccess { get; private set; }
        public Int64 Timestamp { get; private set; }
        public string SubscriptionId { get; private set; }

        [JsonConstructor]
        public BitDataPlusSubscriptionId(BitAccess bitAccess, Int64 timestamp, string subscriptionId)
        {
            BitAccess = bitAccess;
            Timestamp = timestamp;
            SubscriptionId = subscriptionId;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("BitAccess", BitAccess.GetParameterizedSchema(direction)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Int64.MinValue).Maximum(Int64.MaxValue)),
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("BitAccess", "Timestamp", "SubscriptionId")
                .AdditionalProperties(false);
        }

        public object Clone()
        {
            return new BitDataPlusSubscriptionId((BitAccess)BitAccess.Clone(), Timestamp, (string)SubscriptionId.Clone());
        }
    }
}
