using Json.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class BitSubscribeAccess
    {
        public BitAccess BitAccess { get; private set; }
        public UInt32 Period { get; private set; }

        public BitSubscribeAccess(BitAccess bitAccess, UInt32 period)
        {
            BitAccess = bitAccess;
            Period = period;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("BitAccess", BitAccess.GetParameterizedSchema(direction)),
                ("Period", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(VconBase.MinSubscriptionPeriod).Maximum(UInt32.MaxValue))
                )
                .Required("BitAccess", "Period")
                .AdditionalProperties(false);
        }
    }
}
