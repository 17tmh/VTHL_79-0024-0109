using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class BitData : ICloneable
    {
        public BitAccess BitAccess { get; private set; }
        public Int64 Timestamp { get; private set; }

        [JsonConstructor]
        public BitData(BitAccess bitAccess, Int64 timestamp)
        {
            BitAccess = bitAccess;
            Timestamp = timestamp;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("BitAccess", BitAccess.GetParameterizedSchema(direction)),
                ("Timestamp", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Int64.MinValue).Maximum(Int64.MaxValue))
                )
                .Required("BitAccess", "Timestamp")
                .AdditionalProperties(false);
        }

        public object Clone()
        {
            return new BitData((BitAccess)BitAccess.Clone(), Timestamp);
        }
    }
}
