using System;
using System.Collections.Generic;
using Json.Schema;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectMeasurementAccess
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public UInt32 StartInMs { get; private set; }
        public UInt32 DurationInMs { get; private set; }
        public UInt32 PeriodInMs { get; private set; }

        [JsonConstructor]
        public ObjectMeasurementAccess(ObjectAccess objectAccess, UInt32 startInMs, UInt32 durationInMs, UInt32 periodInMs)
        {
            ObjectAccess = objectAccess;
            StartInMs = startInMs;
            DurationInMs = durationInMs;
            PeriodInMs = periodInMs;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ObjectAccess", ObjectAccess.GetParameterizedSchema(direction)),
                ("StartInMs", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue)),
                ("DurationInMs", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue)),
                ("PeriodInMs", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("ObjectAccess", "StartInMs", "DurationInMs", "PeriodInMs")
                .AdditionalProperties(false)
                // If Duration is not 0, then Period must be at least VconBase.MinSubscriptionPeriod
                .If(new JsonSchemaBuilder().Properties(("DurationInMs", new JsonSchemaBuilder().Minimum(1))))
                .Then(new JsonSchemaBuilder().Properties(("PeriodInMs", new JsonSchemaBuilder().Minimum(VconBase.MinPeriodInMs))));
        }
    }
}