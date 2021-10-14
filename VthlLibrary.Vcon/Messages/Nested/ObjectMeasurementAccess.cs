using System;
using System.Collections.Generic;
using Json.Schema;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectMeasurementAccess
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public UInt32 Start { get; private set; }
        public UInt32 Duration { get; private set; }
        public UInt32 Period { get; private set; }

        [JsonConstructor]
        public ObjectMeasurementAccess(ObjectAccess objectAccess, UInt32 start, UInt32 duration, UInt32 period)
        {
            ObjectAccess = objectAccess;
            Start = start;
            Duration = duration;
            Period = period;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(direction)),
                ("Start", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue)),
                ("Duration", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue)),
                ("Period", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("ObjectAccess", "Start", "Duration", "Period")
                .AdditionalProperties(false);
        }
    }
}