using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;

namespace VthlLibrary.Vcon.Messages.Nested
{
    public class ObjectAccess
    {
        public const string IdentifierRead = "Read";
        public const string IdentifierWriteByte = "WriteByte";
        public const string IdentifierWriteWord = "WriteWord";
        public const string IdentifierWriteDoubleWord = "WriteDoubleWord";

        public const string IdentifierSuccessWrite = "SuccessWrite";
        public const string IdentifierSuccessReadByte = "SuccessReadByte";
        public const string IdentifierSuccessReadWord = "SuccessReadWord";
        public const string IdentifierSuccessReadDoubleWord = "SuccessReadDoubleWord";
        public const string IdentifierError = "Error";

        //[Required]
        //public byte AccessCode { get; set; }
        //[Required]
        //public UInt16 Address { get; set; }
        //[Required]
        //public byte Index { get; set; }
        //[Required]
        //public UInt32 Data { get; set; }


        public string IdentifierString { get; private set; }
        public UInt16 Address { get; private set; }
        public Byte Index { get; private set; }
        public UInt32 Data { get; private set; }

        //[JsonConstructor]
        //public ObjectAccess(byte accessCode, ushort address, byte index, uint data)
        //{
        //    AccessCode = accessCode;
        //    Address = address;
        //    Index = index;
        //    Data = data;
        //}

        [JsonConstructor]
        public ObjectAccess(string identifierString, ushort address, byte index, uint data)
        {
            IdentifierString = identifierString;
            Address = address;
            Index = index;
            Data = data;
        }

        public static JsonSchema GetAdaptedSchema(string direction)
        {
            JsonSchema IdentifierStringSchema;

            if (direction == Header.DirectionFromClientToVcon)
            {
                IdentifierStringSchema = new JsonSchemaBuilder().Enum(IdentifierRead, IdentifierWriteByte, IdentifierWriteWord, IdentifierWriteDoubleWord);
            }
            else if (direction == Header.DirectionFromVconToClient)
            {
                IdentifierStringSchema = new JsonSchemaBuilder().Enum(IdentifierSuccessWrite, IdentifierSuccessReadByte, IdentifierSuccessReadWord, IdentifierSuccessReadDoubleWord, IdentifierError);
            }
            else
            {
                throw new ArgumentException();
            }

            return new JsonSchemaBuilder()
                .Type(SchemaValueType.Object)
                .Properties(
                ("IdentifierString", IdentifierStringSchema),
                ("Address", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt16.MinValue).Maximum(UInt16.MaxValue)),
                ("Index", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(Byte.MinValue).Maximum(Byte.MaxValue)),
                ("Data", new JsonSchemaBuilder().Type(SchemaValueType.Integer).Minimum(UInt32.MinValue).Maximum(UInt32.MaxValue))
                )
                .Required("IdentifierString", "Address", "Index", "Data")
                .AdditionalProperties(false);
        }
    }
}
