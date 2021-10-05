using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Text.Json.Serialization;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon.Messages
{
    public class ObjectRequest : IVconMessage
    {
        public static readonly string MessageName;
        public static readonly string MessageDirection;
        public static readonly JsonSchema MessageSchema;

        public Header Header { get; private set; }
        public ObjectAccess ObjectAccess { get; private set; }

        //// Common header
        //[Required]
        //public Header Header { get; set; }

        //// Message-specific data
        //[Required]
        //public ObjectAccess ObjDirFrame { get; set; }

        //[JsonConstructor]
        //public ObjectRequest(Header header, ObjectAccess objDirFrame)
        //{
        //    Header = header;
        //    ObjDirFrame = objDirFrame;
        //}

        //public ObjectRequest(Byte accessCode, UInt16 address, Byte index, UInt32 data)
        //{
        //    Header = new Header(GetType().Name, VconBase.ClientToVcon, VconBase.SessionIdForConstructor);
        //    ObjDirFrame = new ObjectAccess(accessCode, address, index, data);
        //}

        static ObjectRequest()
        {
            MessageName = typeof(ObjectRequest).Name;
            MessageDirection = Header.DirectionFromClientToVcon;
            MessageSchema = new JsonSchemaBuilder()
                .Title($"{MessageName}.Schema")
                .Type(SchemaValueType.Object)
                .Properties(
                ("Header", Header.GetAdaptedSchema(MessageName, MessageDirection)),
                ("ObjectAccess", ObjectAccess.GetAdaptedSchema(MessageDirection))
                )
                .Required("Header", "ObjectAccess")
                .AdditionalProperties(false);
        }

        [JsonConstructor]
        public ObjectRequest(Header header, ObjectAccess objectAccess)
        {
            Header = header;
            ObjectAccess = objectAccess;
        }

        public ObjectRequest(string sessionId, ObjectAccess objectAccess)
            : this(new Header(MessageName, MessageDirection, sessionId), objectAccess) { }

        public ObjectRequest(ObjectAccess objectAccess)
            : this(new Header(MessageName, MessageDirection), objectAccess) { }

    }
}
