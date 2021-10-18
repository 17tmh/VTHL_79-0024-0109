using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectData: ICloneable
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public Int64 Timestamp { get; private set; }

        [JsonConstructor]
        public ObjectData(ObjectAccess objectAccess, Int64 timestamp)
        {
            ObjectAccess = objectAccess;
            Timestamp = timestamp;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(direction)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Int64.MinValue).Maximum(Int64.MaxValue))
                )
                .Required("ObjectAccess", "Timestamp")
                .AdditionalProperties(false);
        }

        public object Clone()
        {
            return new ObjectData((ObjectAccess)ObjectAccess.Clone(), Timestamp);
        }
    }
}
