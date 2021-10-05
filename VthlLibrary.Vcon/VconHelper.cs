using Json.Schema;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using VthlLibrary.Hs4;
using VthlLibrary.Vcon.Messages.Nested;

namespace VthlLibrary.Vcon
{
    public static class VconHelper
    { 
        public static string SerializeToJson(this IVconMessage obj, bool indented = false)
        {
            return JsonSerializer.Serialize(obj, obj.GetType(), new JsonSerializerOptions() { WriteIndented = indented });
        }

        public static string SerializeToJson(this JsonSchema obj, bool indented = false)
        {
            return JsonSerializer.Serialize(obj, obj.GetType(), new JsonSerializerOptions() { WriteIndented = indented });
        }

        public static string GetAllNestedMessages(this ValidationResults result)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var item in result.GetAllNestedResults())
            {
                if (item.Message is not null)
                {
                    sb.AppendLine($"{item.SchemaLocation.Source} : {item.Message}");
                }
            }

            return sb.ToString();
        }

        private static List<ValidationResults> GetAllNestedResults(this ValidationResults result)
        {
            List<ValidationResults> list = new List<ValidationResults>();
            int counter = 0;

            result.AddToList(list, ref counter);

            return list;
        }

        private static void AddToList(this ValidationResults result, List<ValidationResults> list, ref int counter)
        {
            list.Add(result);
            counter++;

            foreach (var item in result.NestedResults)
            {
                item.AddToList(list, ref counter);
            }
        }

        public static double GetUs(this Stopwatch s)
        {
            return (double)s.ElapsedTicks / (double)Stopwatch.Frequency * (double)1000000;
        }

        public static ObjectAccess ToObjectAccess(this ObjDirFrame objDirFrame)
        {
            switch(objDirFrame.RequestResponseCode)
            {
                case (byte)ObjDirRequest.RequestCode.Read:
                    return new ObjectAccess(ObjectAccess.IdentifierRead, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirRequest.RequestCode.Write1Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierWriteByte, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirRequest.RequestCode.Write2Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierWriteWord, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirRequest.RequestCode.Write4Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierWriteDoubleWord, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);

                case (byte)ObjDirResponse.ResponseCode.SuccessWrite:
                    return new ObjectAccess(ObjectAccess.IdentifierSuccessWrite, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirResponse.ResponseCode.SuccessRead1Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierSuccessReadByte, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirResponse.ResponseCode.SuccessRead2Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierSuccessReadWord, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirResponse.ResponseCode.SuccessRead4Byte:
                    return new ObjectAccess(ObjectAccess.IdentifierSuccessReadDoubleWord, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);
                case (byte)ObjDirResponse.ResponseCode.Error:
                    return new ObjectAccess(ObjectAccess.IdentifierError, objDirFrame.Address, objDirFrame.Index, objDirFrame.Data);

                default: return null;
            }
        }

        public static ObjDirFrame ToObjDirFrame(this ObjectAccess objectAccess)
        {
            switch (objectAccess.IdentifierString)
            {
                case ObjectAccess.IdentifierRead:
                    return new ObjDirRequest(ObjDirRequest.RequestCode.Read, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierWriteByte:
                    return new ObjDirRequest(ObjDirRequest.RequestCode.Write1Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierWriteWord:
                    return new ObjDirRequest(ObjDirRequest.RequestCode.Write2Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierWriteDoubleWord:
                    return new ObjDirRequest(ObjDirRequest.RequestCode.Write4Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);

                case ObjectAccess.IdentifierSuccessWrite:
                    return new ObjDirResponse(ObjDirResponse.ResponseCode.SuccessWrite, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierSuccessReadByte:
                    return new ObjDirResponse(ObjDirResponse.ResponseCode.SuccessRead1Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierSuccessReadWord:
                    return new ObjDirResponse(ObjDirResponse.ResponseCode.SuccessRead2Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierSuccessReadDoubleWord:
                    return new ObjDirResponse(ObjDirResponse.ResponseCode.SuccessRead4Byte, objectAccess.Address, objectAccess.Index, objectAccess.Data);
                case ObjectAccess.IdentifierError:
                    return new ObjDirResponse(ObjDirResponse.ResponseCode.Error, objectAccess.Address, objectAccess.Index, objectAccess.Data);

                default: return null;
            }
        }
    }
}