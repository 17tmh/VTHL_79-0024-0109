using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectDataPlusSubscriptionId
    {
        public ObjectAccess ObjectAccess { get; set; }
        public Int64 Timestamp { get; set; }
        public UInt32 SubscriptionId { get; set; }

        [JsonConstructor]
        public ObjectDataPlusSubscriptionId(ObjectAccess objectAccess, Int64 timestamp, UInt32 subscriptionId)
        {
            ObjectAccess = objectAccess;
            Timestamp = timestamp;
            SubscriptionId = subscriptionId;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(direction)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Int64.MinValue).Maximum(Int64.MaxValue)),
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("ObjectAccess", "Timestamp", "SubscriptionId")
                .AdditionalProperties(false);
        }
    }
}
