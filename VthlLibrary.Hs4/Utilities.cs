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
        const NumberStyles HexStyle = NumberStyles.AllowHexSpecifier;
        const NumberStyles UIntStyle = NumberStyles.None;
        const NumberStyles FloatStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;


        public static bool HasHexPrefix(this string s)
        {
            return s.StartsWith(HexPrefix_0x);
        }

        public static bool TryConvertToUInt32(this string s, out UInt32 result)
        {
            if (s.HasHexPrefix())
            {
                return UInt32.TryParse(s.Substring(HexPrefix_0x.Length), HexStyle, null, out result);
            }
            else
            {
                return UInt32.TryParse(s, UIntStyle, null, out result);
            }
        }

        public static bool TryConvertToUInt16(this string s, out UInt16 result)
        {
            if (s.HasHexPrefix())
            {
                return UInt16.TryParse(s.Substring(HexPrefix_0x.Length), HexStyle, null, out result);
            }
            else
            {
                return UInt16.TryParse(s, UIntStyle, null, out result);
            }
        }

        public static bool TryConvertToByte(this string s, out byte result)
        {
            if (s.HasHexPrefix())
            {
                return byte.TryParse(s.Substring(HexPrefix_0x.Length), HexStyle, null, out result);
            }
            else
            {
                return byte.TryParse(s, UIntStyle, null, out result);
            }
        }

        public static bool TryConvertToFloat(this string s, out float result)
        {
            return float.TryParse(s, FloatStyle, CultureInfo.InvariantCulture, out result);
        }

        public static byte[] CombineWith(this byte[] first, byte[] second)
        {
            byte[] result = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, result, 0, first.Length);
            Buffer.BlockCopy(second, 0, result, first.Length, second.Length);
            return result;
        }

        public static byte[] ConcatenateAll(this byte[][] jaggedArray)
        {
            byte[] result = new byte[jaggedArray.Sum(x => x.Length)];
            int resultOffset = 0;
            foreach (var array in jaggedArray)
            {
                Buffer.BlockCopy(array, 0, result, resultOffset, array.Length);
                resultOffset += array.Length;
            }
            return result;
        }

        public static string ToHex(this byte value)
        {
            return value.ToString("X2");
        }

        public static string GetStringRepresentationHex(this byte[] byteArray)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var element in byteArray)
            {
                stringBuilder.Append(element.ToString("X2") + " ");
            }
            return stringBuilder.ToString().RemoveTrailingSpaceCharacter();
        }

        public static string GetStringRepresentationDec(this byte[] byteArray)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (var element in byteArray)
            {
                stringBuilder.Append(element.ToString() + " ");
            }
            return stringBuilder.ToString().RemoveTrailingSpaceCharacter();
        }

        public static string RemoveTrailingSpaceCharacter(this string s)
        {
            if (s == string.Empty || s[s.Length - 1] != ' ')
            {
                return s;
            }
            else
            {
                return s.Substring(0, s.Length - 1);
            }
        }

        public static T[] SubArray<T>(this T[] sourceArray, int offset, int length)
        {
            T[] destinationArray = new T[length];
            Array.Copy(sourceArray, offset, destinationArray, 0, length);
            return destinationArray;
        }

        public static bool IsEmpty<T>(this List<T> list)
        {
            return list.Count == 0;
        }

        public static bool HasElementsOfSingleType<T>(this List<T> list)
        {
            if (list.IsEmpty())
            {
                return true;
            }
            Type firstElementType = list[0].GetType();
            foreach (var element in list)
            {
                if (firstElementType.Equals(element.GetType()) == false)
                {
                    return false;
                }
            }
            return true;
        }

        public static string AlignRight(this string s, uint minWidth)
        {
            if (s.Length < minWidth)
            {
                return s.AddWhitespaceCharsOnLeftSide((uint)(minWidth - s.Length));
            }
            else
            {
                return s;
            }
        }

        public static string AlignLeft(this string s, uint minWidth)
        {
            if (s.Length < minWidth)
            {
                return s.AddWhitespaceCharsOnRightSide((uint)(minWidth - s.Length));
            }
            else
            {
                return s;
            }
        }

        public static string AddWhitespaceCharsOnLeftSide(this string s, uint numberOfChars)
        {
            return GetWhitespaceString(numberOfChars) + s;
        }

        public static string AddWhitespaceCharsOnRightSide(this string s, uint numberOfChars)
        {
            return s + GetWhitespaceString(numberOfChars);
        }

        public static string GetWhitespaceString(uint length)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (uint i = 0; i < length; i++)
            {
                stringBuilder.Append(" ");
            }
            return stringBuilder.ToString();
        }
    }
}
