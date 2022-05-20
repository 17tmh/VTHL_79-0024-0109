using System.Text;
using VthlLibrary.Hs4.Extensions;

namespace VthlLibrary.Hs4
{
    public sealed class ObjDirResponse : ObjDirFrame
    {
        public enum ResponseCode : byte
        {
            SuccessWrite = 0x60,
            SuccessRead1Byte = 0x4F,
            SuccessRead2Byte = 0x4B,
            SuccessRead4Byte = 0x43,
            Error = 0x80,
        }

        public const string SuccessWrite = "swr";
        public const string SuccessReadByte = "srb";
        public const string SuccessReadWord = "srw";
        public const string SuccessReadDoubleWord = "srd";
        public const string SuccessReadFloat = "srf";
        public const string Error = "err";

        public ObjDirResponse(ResponseCode responseCode, UInt16 address, byte index, UInt32 responseData)
        {
            RequestResponseCode = (byte)responseCode;
            Address = address;
            Index = index;
            Data = responseData;
        }

        public static ObjDirResponse TryBuildFromByteArray(byte[] input)
        {
            if (input.Length != ObjDirFrame.Length)
            {
                return null;
            }

            if (Enum.IsDefined(typeof(ResponseCode), input[0]) == false)
            {
                return null;
            }

            ResponseCode responseId = (ResponseCode)input[0];
            UInt16 address = BitConverter.ToUInt16(input, 1);
            byte index = input[3];
            UInt32 responseData = BitConverter.ToUInt32(input, 4);

            /* Building was only successful if this return is reached. */
            return new ObjDirResponse(responseId, address, index, responseData);
        }

        /// <summary>
        /// Output depends on the request!
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string ToUserView(ObjDirRequest request)
        {
            if (IsPossibleResponseTo(request) == false)
            {
                return "Impossible response to given request.";
            }

            StringBuilder returnStr = new StringBuilder();

            string responseString = GetResponseString(request.IsFloatData);

            returnStr.Append($"{responseString.AlignRight(Visualization.GetReqResStringFieldWidth())} | ");
            returnStr.Append($"0x{Address.ToString("X4")} | ");
            returnStr.Append($"0x{Index.ToString("X2")} | ");

            switch (responseString)
            {
                case SuccessWrite:
                    {
                        switch (request.GetRequestString())
                        {
                            case ObjDirRequest.WriteByte:
                                {
                                    returnStr.Append($"0x{DataAsByte.ToString("X2")} = {DataAsByte.ToString()}");
                                    break;
                                }
                            case ObjDirRequest.WriteWord:
                                {
                                    returnStr.Append($"0x{DataAsUInt16.ToString("X4")} = {DataAsUInt16.ToString()}");
                                    break;
                                }
                            case ObjDirRequest.WriteDoubleWord:
                                {
                                    returnStr.Append($"0x{Data.ToString("X8")} = {Data.ToString()}");
                                    break;
                                }
                            case ObjDirRequest.WriteFloat:
                                {
                                    returnStr.Append($"0x{Data.ToString("X8")} = {DataAsFloat.ToString("0.0######")}");
                                    break;
                                }
                            default:
                                {
                                    break;
                                }
                        }
                        break;
                    }
                case SuccessReadByte:
                    {
                        returnStr.Append($"0x{DataAsByte.ToString("X2")} = {DataAsByte.ToString()}");
                        break;
                    }
                case SuccessReadWord:
                    {
                        returnStr.Append($"0x{DataAsUInt16.ToString("X4")} = {DataAsUInt16.ToString()}");
                        break;
                    }
                case SuccessReadDoubleWord:
                    {
                        returnStr.Append($"0x{Data.ToString("X8")} = {Data.ToString()}");
                        break;
                    }
                case SuccessReadFloat:
                    {
                        returnStr.Append($"0x{Data.ToString("X8")} = {DataAsFloat.ToString("0.0######")}");
                        break;
                    }
                case Error:
                    {
                        returnStr.Append($"0x{Data.ToString("X8")} = {Data.ToString()}");
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            return returnStr.ToString();
        }

        public bool IsPossibleResponseTo(ObjDirRequest request)
        {
            switch ((ResponseCode)RequestResponseCode)
            {
                case ResponseCode.SuccessWrite:
                    {
                        if (((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Write1Byte)
                            && ((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Write2Byte)
                            && ((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Write4Byte))
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                case ResponseCode.SuccessRead1Byte:
                    {
                        if ((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Read)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                case ResponseCode.SuccessRead2Byte:
                    {
                        if ((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Read)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                case ResponseCode.SuccessRead4Byte:
                    {
                        if ((ObjDirRequest.RequestCode)request.RequestResponseCode != ObjDirRequest.RequestCode.Read)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                case ResponseCode.Error:
                    {
                        return true;
                    }
                default:
                    {
                        return false;
                    }
            }
        }

        private string GetResponseString(bool? dataIsFloat)
        {
            switch ((ResponseCode)RequestResponseCode)
            {
                case ResponseCode.SuccessWrite:
                    {
                        return SuccessWrite;
                    }
                case ResponseCode.SuccessRead1Byte:
                    {
                        return SuccessReadByte;
                    }
                case ResponseCode.SuccessRead2Byte:
                    {
                        return SuccessReadWord;
                    }
                case ResponseCode.SuccessRead4Byte:
                    {
                        if (dataIsFloat.HasValue)
                        {
                            if (dataIsFloat.Value)
                            {
                                return SuccessReadFloat;
                            }
                            else
                            {
                                return SuccessReadDoubleWord;
                            }
                        }
                        else
                        {
                            return SuccessReadDoubleWord;
                        }
                    }
                default:
                    {
                        return Error;
                    }
            }
        }
    }
}
