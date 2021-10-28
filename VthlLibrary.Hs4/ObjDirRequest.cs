using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace VthlLibrary.Hs4
{
    public sealed class ObjDirRequest : ObjDirFrame
    {
        public enum RequestCode : byte
        {
            Write1Byte = 0x2F,
            Write2Byte = 0x2B,
            Write4Byte = 0x23,
            Read = 0x40,
        }

        public const string WriteByte = "wrb";
        public const string WriteWord = "wrw";
        public const string WriteDoubleWord = "wrd";
        public const string WriteFloat = "wrf";
        public const string Read = "rd";
        public const string ReadFloat  = "rf";

        public const int ReadNumOfArgs = 3;
        public const int WriteNumOfArgs = 4;

        public bool? IsFloatData { get; private set; }

        public ObjDirRequest(RequestCode requestCode, UInt16 address, byte index, UInt32 requestData, bool? isFloatData)
        {
            RequestResponseCode = (byte)requestCode;
            Address = address;
            Index = index;
            Data = requestData;
            IsFloatData = isFloatData;
        }

        public ObjDirRequest(RequestCode requestCode, UInt16 address, byte index, UInt32 requestData)
            : this(requestCode, address, index, requestData, null) { }

        public static ObjDirRequest TryBuildFromString(string input)
        {
            char[] separator = { ' ' };
            string[] args = input.Split(separator, StringSplitOptions.RemoveEmptyEntries);

            RequestCode requestCode;
            UInt16 address;
            byte index;
            UInt32 requestData;
            bool isFloatData = false;

            /* Accept only 3 (READ) or 4 (WRITE) arguments */
            if ((args.Length != ReadNumOfArgs)
                && (args.Length != WriteNumOfArgs))
            {
                return null;
            }
            else
            {
                /* Try to convert address and index */
                if (Utilities.TryConvertToUInt16(args[1], out address) != true
                    || Utilities.TryConvertToByte(args[2], out index) != true)
                {
                    return null;
                }
            }

            switch (args.Length)
            {
                /* READ command always with 3 arguments */
                case ReadNumOfArgs:
                    {
                        if (args[0] == Read)
                        {
                            requestCode = RequestCode.Read;
                        }
                        else if (args[0] == ReadFloat)
                        {
                            requestCode = RequestCode.Read;
                            isFloatData = true;
                        }
                        else
                        {
                            return null;
                        }

                        requestData = 0;
                        break;
                    }

                /* WRITE command always with 4 arguments */
                case WriteNumOfArgs:
                    {
                        if (args[0] == WriteByte)
                        {
                            requestCode = RequestCode.Write1Byte;
                            if (Utilities.TryConvertToByte(args[3], out byte resultByte) != true)
                            {
                                return null;
                            }
                            requestData = (UInt32)resultByte;
                        }
                        else if (args[0] == WriteWord)
                        {
                            requestCode = RequestCode.Write2Byte;
                            if (Utilities.TryConvertToUInt16(args[3], out UInt16 resultUInt16) != true)
                            {
                                return null;
                            }
                            requestData = (UInt32)resultUInt16;
                        }
                        else if (args[0] == WriteDoubleWord)
                        {
                            requestCode = RequestCode.Write4Byte;
                            if (Utilities.TryConvertToUInt32(args[3], out UInt32 resultUInt32) != true)
                            {
                                return null;
                            }
                            requestData = resultUInt32;
                        }
                        else if (args[0] == WriteFloat)
                        {
                            requestCode = RequestCode.Write4Byte;
                            isFloatData = true;
                            if (float.TryParse(args[3], out float resultFloat) != true)
                            {
                                return null;
                            }
                            if (float.IsInfinity(resultFloat) || float.IsNaN(resultFloat))
                            {
                                return null;
                            }
                            requestData = BitConverter.ToUInt32(BitConverter.GetBytes(resultFloat), 0);
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                default:
                    {
                        throw new Exception(Visualization.ExceptionString + Environment.NewLine + MethodBase.GetCurrentMethod().ToString());
                    }
            }

            /* Building was only successful if this return is reached. */
            return new ObjDirRequest(requestCode, address, index, requestData, isFloatData); ;
        }


        public string ToUserView()
        {
            StringBuilder returnStr = new StringBuilder();

            returnStr.Append($"{GetRequestString().AlignRight(Visualization.GetReqResStringFieldWidth())} | ");
            returnStr.Append($"0x{Address.ToString("X4")} | ");
            returnStr.Append($"0x{Index.ToString("X2")}");

            switch (GetRequestString())
            {
                case WriteByte:
                    {
                        returnStr.Append($" | 0x{DataAsByte.ToString("X2")} = {DataAsByte.ToString()}");
                        break;
                    }
                case WriteWord:
                    {
                        returnStr.Append($" | 0x{DataAsUInt16.ToString("X4")} = {DataAsUInt16.ToString()}");
                        break;
                    }
                case WriteDoubleWord:
                    {
                        returnStr.Append($" | 0x{Data.ToString("X8")} = {Data.ToString()}");
                        break;
                    }
                case WriteFloat:
                    {
                        returnStr.Append($" | 0x{Data.ToString("X8")} = {DataAsFloat.ToString("0.0######")}");
                        break;
                    }
                case Read:
                    {
                        /* Don't show Data */
                        break;
                    }
                case ReadFloat:
                    {
                        /* Don't show Data */
                        break;
                    }
                default:
                    {
                        returnStr.Append($" | 0x{Data.ToString("X8")} = {DataAsByte.ToString()}");
                        break;
                    }
            }

            return returnStr.ToString();
        }

        public string GetRequestString()
        {
            switch ((RequestCode)RequestResponseCode)
            {
                case RequestCode.Write1Byte:
                    {
                        return WriteByte;
                    }
                    
                case RequestCode.Write2Byte:
                    {
                        return WriteWord;
                    }
                    
                case RequestCode.Write4Byte:
                    {
                        if(IsFloatData.HasValue)
                        {
                            if (IsFloatData.Value)
                            {
                                return WriteFloat;
                            }
                            else
                            {
                                return WriteDoubleWord;
                            }
                        }
                        else
                        {
                            return WriteDoubleWord;
                        }


                    }

                case RequestCode.Read:
                    {
                        if (IsFloatData.HasValue)
                        {
                            if (IsFloatData.Value)
                        {
                            return ReadFloat;
                        }
                        else
                        {
                            return Read;
                        }
                        }
                        else
                        {
                            return Read;
                        }
                    }
                default:
                    {
                        throw new Exception(Visualization.ExceptionString + Environment.NewLine + MethodBase.GetCurrentMethod().ToString());
                    }
            }
        }
    }
}
