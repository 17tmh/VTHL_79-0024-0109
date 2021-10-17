using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Udp
{
    public static class BitwiseOperator
    {
        public static List<byte> CheckByteForReadNumbers(byte data, List<byte> read )
        {
            List<byte> result = new List<byte>();
            foreach (var number in read)
            {
                if (number > 7) throw new InvalidBitnumberException();
                if ((data & (1 << number)) == 0)
                {
                    result.Add(0);
                }
                else
                {
                    result.Add(1);
                }
            }
            return result;
        }

        public static List<byte> CheckWordForReadNumbers(UInt16 data, List<byte> read)
        {
            List<byte> result = new List<byte>();
            foreach (var number in read)
            {
                if (number > 15) throw new InvalidBitnumberException();
                if ((data & (1 << number)) == 0)
                {
                    result.Add(0);
                }
                else
                {
                    result.Add(1);
                }
            }
            return result;
        }

        public static List<byte> CheckDoubleWordForReadNumbers(UInt32 data, List<byte> read)
        {
            List<byte> result = new List<byte>();
            foreach (var number in read)
            {
                if (number > 31) throw new InvalidBitnumberException();
                if ((data & (1 << number)) == 0)
                {
                    result.Add(0);
                }
                else
                {
                    result.Add(1);
                }
            }
            return result;
        }


        public static void PerformOperations(ref byte inAndOut, List<byte> toggle, List<byte> clear, List<byte> set)
        {
            Toggle(ref inAndOut, GetByteMask(toggle));
            Clear(ref inAndOut, GetByteMask(clear));
            Set(ref inAndOut, GetByteMask(set));
        }

        public static void PerformOperations(ref UInt16 inAndOut, List<byte> toggle, List<byte> clear, List<byte> set)
        {
            Toggle(ref inAndOut, GetWordMask(toggle));
            Clear(ref inAndOut, GetWordMask(clear));
            Set(ref inAndOut, GetWordMask(set));
        }

        public static void PerformOperations(ref UInt32 inAndOut, List<byte> toggle, List<byte> clear, List<byte> set)
        {
            Toggle(ref inAndOut, GetDoubleWordMask(toggle));
            Clear(ref inAndOut, GetDoubleWordMask(clear));
            Set(ref inAndOut, GetDoubleWordMask(set));
        }


        static byte GetByteMask(List<byte> list)
        {
            byte result = 0;
            foreach (var number in list)
            {
                if (number > 7) throw new InvalidBitnumberException();
                byte tempMask = (byte)(1 << number);
                Set(ref result, tempMask);
            }
            return result;
        }

        static UInt16 GetWordMask(List<byte> list)
        {
            UInt16 result = 0;
            foreach (var number in list)
            {
                if (number > 15) throw new InvalidBitnumberException();
                UInt16 tempMask = (UInt16)(1 << number);
                Set(ref result, tempMask);
            }
            return result;
        }

        static UInt32 GetDoubleWordMask(List<byte> list)
        {
            UInt32 result = 0;
            foreach (var number in list)
            {
                if (number > 31) throw new InvalidBitnumberException();
                UInt32 tempMask = (UInt32)(1 << number);
                Set(ref result, tempMask);
            }
            return result;
        }

        static void Toggle(ref byte inAndout, byte mask)
        {
            inAndout = (byte)(inAndout ^ mask);
        }

        static void Clear(ref byte inAndout, byte mask)
        {
            inAndout = (byte)(inAndout & ~mask);
        }

        static void Set(ref byte inAndout, byte mask)
        {
            inAndout = (byte)(inAndout | mask);
        }

        static void Toggle(ref UInt16 inAndout, UInt16 mask)
        {
            inAndout = (UInt16)(inAndout ^ mask);
        }

        static void Clear(ref UInt16 inAndout, UInt16 mask)
        {
            inAndout = (UInt16)(inAndout & ~mask);
        }

        static void Set(ref UInt16 inAndout, UInt16 mask)
        {
            inAndout = (UInt16)(inAndout | mask);
        }

        static void Toggle(ref UInt32 inAndout, UInt32 mask)
        {
            inAndout = (UInt32)(inAndout ^ mask);
        }

        static void Clear(ref UInt32 inAndout, UInt32 mask)
        {
            inAndout = (UInt32)(inAndout & ~mask);
        }

        static void Set(ref UInt32 inAndout, UInt32 mask)
        {
            inAndout = (UInt32)(inAndout | mask);
        }
    }
}
