using System;
using System.Collections.Generic;
using Json.Schema;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class BitAccess : ICloneable
    {
        public const string ErrorBitNumberTooBig = "ErrorBitNumberTooBig";
        public const string ErrorHs4Communication = "ErrorHs4Communication";

        public const Byte MinBitNumber = 0;
        public const Byte MaxBitNumber = 31;
        public const Byte BitCleared = 0;
        public const Byte BitSet = 1;

        public string ErrorMessage { get; private set; }  // Must be an empty string in request.
                                                          // No error occured if it's an emtpy string in response.
        public UInt16 Address { get; private set; }
        public Byte Index { get; private set; }

        public List<Byte> Toggle { get; private set; }      // Will be applied first.
        public List<Byte> Clear { get; private set; }       // Will be applied second.
        public List<Byte> Set { get; private set; }         // Will be applied third.
        public List<Byte> Read { get; private set; }        // Values of theses bits after possible manipulation will be included in ReadResult
        public List<Byte> ReadResult { get; private set; }  // The sequence remains the same! Example:
                                                            // Read = [0, 10, 5] --> ReadResult = [1, 0, 0]
                                                            // means Bit 0 = 1, Bit 10 = 0, Bit 5 = 0

        [JsonConstructor]
        public BitAccess(string errorMessage, UInt16 address, Byte index, List<Byte> toggle, List<Byte> clear, List<Byte> set, List<Byte> read, List<Byte> readResult)
        {
            ErrorMessage = errorMessage;
            Address = address;
            Index = index;
            Toggle = toggle;
            Clear = clear;
            Set = set;
            Read = read;
            ReadResult = readResult;
        }

        public static JsonSchema GetParameterizedSchema(string direction)
        {
            JsonSchema ErrorMessageSchema;
            JsonSchema ReadResultSchema;

            if (direction == Header.DirectionFromClientToVcon)
            {
                ErrorMessageSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Const(String.Empty);
                ReadResultSchema = new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(MinBitNumber).Maximum(MaxBitNumber)).UniqueItems(true);
            }
            else if (direction == Header.DirectionFromVconToClient || direction == Header.DirectionFromVconToListener)
            {
                ErrorMessageSchema = new JsonSchemaBuilder().Type(SchemaValueType.String).Enum(String.Empty, ErrorBitNumberTooBig, ErrorHs4Communication);
                ReadResultSchema = new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(BitCleared).Maximum(BitSet));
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
                ("Toggle", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(MinBitNumber).Maximum(MaxBitNumber)).UniqueItems(true)),
                ("Clear", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(MinBitNumber).Maximum(MaxBitNumber)).UniqueItems(true)),
                ("Set", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(MinBitNumber).Maximum(MaxBitNumber)).UniqueItems(true)),
                ("Read", new JsonSchemaBuilder().Type(SchemaValueType.Array).Items(new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(MinBitNumber).Maximum(MaxBitNumber)).UniqueItems(true)),
                ("ReadResult", ReadResultSchema)
                )
                .Required("ErrorMessage", "Address", "Index", "Toggle", "Clear", "Set", "Read", "ReadResult")
                .AdditionalProperties(false);
        }

        public object Clone()
        {
            return new BitAccess((string)ErrorMessage.Clone(), Address, Index, new List<byte>(Toggle), new List<byte>(Clear), new List<byte>(Set), new List<byte>(Read), new List<byte>(ReadResult));
        }
    }
}