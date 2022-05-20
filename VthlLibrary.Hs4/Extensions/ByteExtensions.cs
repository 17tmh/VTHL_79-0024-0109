using System.Text;

namespace VthlLibrary.Hs4.Extensions
{
    public static class ByteExtensions
    {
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
    }
}
