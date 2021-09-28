using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics;

namespace VthlLibrary.Hs4
{
    static public class Utilities
    {
        const string HexPrefix_0x = "0x";

        public static bool RemoveHexPrefix(string input, out string output)
        {
            if (input.StartsWith(HexPrefix_0x))
            {
                /* Won't throw ArgumentOutOfRangeException if input = "0x" */
                output = input.Substring(HexPrefix_0x.Length);
                return true;
            }
            else
            {
                output = input;
                return false;
            }
        }

        public static bool ConvertStringToUint32(string str, out UInt32 output)
        {
            if (Utilities.RemoveHexPrefix(str, out string temp))
            {
                if (UInt32.TryParse(temp, NumberStyles.HexNumber, null, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (UInt32.TryParse(temp, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static bool ConvertStringToUint16(string str, out UInt16 output)
        {
            if (Utilities.RemoveHexPrefix(str, out string temp))
            {
                if (UInt16.TryParse(temp, NumberStyles.HexNumber, null, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (UInt16.TryParse(temp, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static bool ConvertStringToByte(string str, out byte output)
        {
            if (Utilities.RemoveHexPrefix(str, out string temp))
            {
                if (byte.TryParse(temp, NumberStyles.HexNumber, null, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (byte.TryParse(temp, out output))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Found here:
        /// https://www.techiedelight.com/concatenate-byte-arrays-csharp/
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static byte[] Combine(byte[] first, byte[] second)
        {
            byte[] bytes = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, bytes, 0, first.Length);
            Buffer.BlockCopy(second, 0, bytes, first.Length, second.Length);
            return bytes;
        }

        /// <summary>
        /// Found here:
        /// https://www.techiedelight.com/concatenate-byte-arrays-csharp/
        /// Note: byte[][] is a so called "Jagged Array":
        /// https://docs.microsoft.com/de-de/dotnet/csharp/programming-guide/arrays/jagged-arrays
        /// Dependencies:
        /// using System.Linq;
        /// </summary>
        /// <param name="arrays"></param>
        /// <returns></returns>
        public static byte[] Combine(byte[][] arrays)
        {
            byte[] bytes = new byte[arrays.Sum(a => a.Length)];
            int offset = 0;

            foreach (byte[] array in arrays)
            {
                Buffer.BlockCopy(array, 0, bytes, offset, array.Length);
                offset += array.Length;
            }

            return bytes;
        }

        /// <summary>
        /// Extension Method for byte[].
        /// Returns a string representation of a byte array.
        /// 
        /// Example for formatting:
        /// Input:  {0x12, 0xAB, 1}
        /// Output: "12 AB 01"
        /// </summary>
        /// <param name="byteArray"></param>
        /// <returns></returns>
        public static string GetStringRepr(this byte[] byteArray)
        {
            StringBuilder output = new StringBuilder();

            foreach (byte tempByte in byteArray)
            {
                output.Append(tempByte.ToString("X2") + " ");
            }

            /* Remove trailing space character. */
            if (output.ToString() != String.Empty)
            {
                output.Length--;
            }

            return output.ToString();
        }

        /// <summary>
        /// Extension Method for T[].
        /// Get a subarray of an array between specified indices 
        /// 
        /// Found here:
        /// https://www.techiedelight.com/get-subarray-of-array-csharp/
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="offset"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static T[] SubArray<T>(this T[] array, int offset, int length)
        {
            T[] result = new T[length];
            Array.Copy(array, offset, result, 0, length);
            return result;
        }

        /// <summary>
        /// Extension Method for List<T>.
        /// Find out if the list is empty or not.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsEmpty<T>(this List<T> list)
        {
            return list.Count == 0;
        }

        public static bool HasElementsOfSingleType<T>(this List<T> list)
        {
            if(list.IsEmpty() == false)
            {
                Type type = list[0].GetType();

                foreach(var item in list)
                {
                    if(type.Equals(item.GetType()) == false)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static float UsPerTick(this Stopwatch sw)
        {
            // Stopwatch.Frequency = Ticks per second
            return 1f / (Stopwatch.Frequency * 0.000001f);
        }

    }
}
