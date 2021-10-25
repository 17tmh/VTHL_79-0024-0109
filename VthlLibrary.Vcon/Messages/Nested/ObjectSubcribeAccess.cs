using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectSubcribeAccess
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public UInt32 PeriodInMs { get; private set; }

        [JsonConstructor]
        public ObjectSubcribeAccess(ObjectAccess objectAccess, UInt32 periodInMs)
        {
            ObjectAccess = objectAccess;
            PeriodInMs = periodInMs;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(direction)),
                ("PeriodInMs", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(VconBase.MinPeriodInMs).Maximum(UInt32.MaxValue))
                )
                .Required("ObjectAccess", "PeriodInMs")
                .AdditionalProperties(false);
        }
    }
}
