using System;
using System.Collections.Generic;
using Json.Schema;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class BitAccess
    {
        public const string ErrorBitNumberTooBig = "ErrorBitNumberTooBig";
        public const string ErrorHs4Communication = "ErrorFromHs4";

        public const int MinBitNumber = 0;
        public const int MaxBitNumber = 31;

        public string ErrorMessage { get; private set; }  // Must be an empty string in request.
                                                          // No error occured if it's an emtpy string in response.
        public UInt16 Address { get; private set; }
        public Byte Index { get; private set; }
        public List<UInt32> Toggle { get; private set; }  // Will be applied first.
        public List<UInt32> Clear { get; private set; }   // Will be applied second.
        public List<UInt32> Set { get; private set; }     // Will be applied third.
        public List<UInt32> Read { get; private set; }    // Represents bit state after possible manipulation.

        [JsonConstructor]
        public BitAccess(string errorMessage, UInt16 address, Byte index, List<UInt32> toggle, List<UInt32> clear, List<UInt32> set, List<UInt32> read)
        {
            ErrorMessage = errorMessage;
            Address = address;
            Index = index;
            Toggle = toggle;
            Clear = clear;
            Set = set;
            Read = read;
        }

        public static JsonSchema GetAdaptedSchema(string direction)
        {
            JsonSchema ErrorMessageSchema;
            JsonSchema ReadSchema;

            if (direction == Header.DirectionFromClientToVcon)
            {
                ErrorMessageSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Const(String.Empty);
                ReadSchema = new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).Minimum(MinBitNumber).Maximum(MaxBitNumber).UniqueItems(true);
            }
            else if (direction == Header.DirectionFromVconToClient)
            {
                ErrorMessageSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Enum(String.Empty, ErrorBitNumberTooBig, ErrorHs4Communication);
                ReadSchema = new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(0).Maximum(1));
            }
            else
            {
                throw new ArgumentException();
            }

            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("ErrorMessage", ErrorMessageSchema),
                ("Address", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt16.MinValue).Maximum(UInt16.MaxValue)),
                ("Index", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Byte.MinValue).Maximum(Byte.MaxValue)),
                ("Toggle", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).Minimum(MinBitNumber).Maximum(MaxBitNumber).UniqueItems(true)),
                ("Clear", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).Minimum(MinBitNumber).Maximum(MaxBitNumber).UniqueItems(true)),
                ("Set", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer)).Minimum(MinBitNumber).Maximum(MaxBitNumber).UniqueItems(true)),
                ("Read", ReadSchema)
                )
                .Required("ErrorMessage", "Address", "Index", "Toggle", "Clear", "Set", "Read")
                .AdditionalProperties(false);
        }
    }
}