using System.Globalization;

namespace VthlLibrary.Hs4.Extensions
{
    public static class StringExtensions
    {
        const string HexPrefix_0x = "0x";
        const NumberStyles HexStyle = NumberStyles.AllowHexSpecifier;
        const NumberStyles UIntStyle = NumberStyles.None;
        const NumberStyles FloatStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent;

        public static bool HasHexPrefix(this string s)
        {
            return s.StartsWith(HexPrefix_0x);
        }

        public static bool TryConvertToUInt32(this string s, out uint result)
        {
            if (s.HasHexPrefix())
            {
                return uint.TryParse(s.Substring(HexPrefix_0x.Length), HexStyle, null, out result);
            }
            else
            {
                return uint.TryParse(s, UIntStyle, null, out result);
            }
        }

        public static bool TryConvertToUInt16(this string s, out ushort result)
        {
            if (s.HasHexPrefix())
            {
                return ushort.TryParse(s.Substring(HexPrefix_0x.Length), HexStyle, null, out result);
            }
            else
            {
                return ushort.TryParse(s, UIntStyle, null, out result);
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

        private static string GetWhitespaceString(uint length) => new string(' ', (int)length);

        public static string BackwardToForwardSlash(this string s) => s.Replace(@"\", "/");
    }
}
