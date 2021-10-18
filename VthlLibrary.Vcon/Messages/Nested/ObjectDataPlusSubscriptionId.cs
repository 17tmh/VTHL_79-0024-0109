using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectDataPlusSubscriptionId : ICloneable
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public Int64 Timestamp { get; private set; }
        public string SubscriptionId { get; private set; }

        [JsonConstructor]
        public ObjectDataPlusSubscriptionId(ObjectAccess objectAccess, Int64 timestamp, string subscriptionId)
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
                ("SubscriptionId", new JsonSchemaBuilder().Type(SchemaValueType.String))
                )
                .Required("ObjectAccess", "Timestamp", "SubscriptionId")
                .AdditionalProperties(false);
        }

        public object Clone()
        {
            return new ObjectDataPlusSubscriptionId((ObjectAccess)ObjectAccess.Clone(), Timestamp, (string)SubscriptionId.Clone());
        }
    }
}
