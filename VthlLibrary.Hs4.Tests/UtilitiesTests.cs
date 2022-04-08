using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using VthlLibrary.Hs4;

namespace VthlLibrary.Hs4.NUnitTests
{
    public class UtilitiesTests
    {
        [Test]
        public void GetWhitespaceString_01()
        {
            uint length = 0;
            string output = Utilities.GetWhitespaceString(length);
            Assert.AreEqual(expected: String.Empty, actual: output);
        }

        [Test]
        public void GetWhitespaceString02()
        {
            uint length = 7;
            string output = Utilities.GetWhitespaceString(length);
            Assert.AreEqual(expected: "       ", actual: output);
        }

        [Test]
        public void AddWhitespaceCharsOnLeftSide_01()
        {
            uint numberOfChars = 0;
            string output = "My Test String".AddWhitespaceCharsOnLeftSide(numberOfChars);
            Assert.AreEqual(expected: "My Test String", actual: output);
        }

        [Test]
        public void AddWhitespaceCharsOnLeftSide_02()
        {
            uint numberOfChars = 5;
            string output = "My Test String".AddWhitespaceCharsOnLeftSide(numberOfChars);
            Assert.AreEqual(expected: "     My Test String", actual: output);
        }

        [Test]
        public void AlignRight_01()
        {
            string output = "12345678".AlignRight(0);
            Assert.AreEqual(expected: "12345678", actual: output);
        }

        [Test]
        public void AlignRight_02()
        {
            string output = "12345678".AlignRight(4);
            Assert.AreEqual(expected: "12345678", actual: output);
        }

        [Test]
        public void AlignRight_03()
        {
            string output = "12345678".AlignRight(8);
            Assert.AreEqual(expected: "12345678", actual: output);
        }

        [Test]
        public void AlignRight_04()
        {
            string output = "12345678".AlignRight(9);
            Assert.AreEqual(expected: " 12345678", actual: output);
        }

        [Test]
        public void AlignRight_05()
        {
            string output = "12345678".AlignRight(15);
            Assert.AreEqual(expected: "       12345678", actual: output);
        }

        [Test]
        public void AlignRight_06()
        {
            string output = "".AlignRight(5);
            Assert.AreEqual(expected: "     ", actual: output);
        }

        [Test]
        public void AlignLeft_01()
        {
            string output = "12345678".AlignLeft(0);
            Assert.AreEqual(expected: "12345678", actual: output);
        }

        [Test]
        public void AlignLeft_02()
        {
            string output = "12345".AlignLeft(3);
            Assert.AreEqual(expected: "12345", actual: output);
        }

        [Test]
        public void AlignLeft_03()
        {
            string output = "12345".AlignLeft(5);
            Assert.AreEqual(expected: "12345", actual: output);
        }

        [Test]
        public void AlignLeft_04()
        {
            string output = "12345".AlignLeft(8);
            Assert.AreEqual(expected: "12345   ", actual: output);
        }

        [Test]
        public void AlignLeft_05()
        {
            string output = string.Empty.AlignLeft(8);
            Assert.AreEqual(expected: "        ", actual: output);
        }

        [Test]
        public void HasElementsOfSingleType_01()
        {
            List<IComparable> testList = new List<IComparable>();
            Assert.IsTrue(testList.HasElementsOfSingleType());
        }

        [Test]
        public void HasElementsOfSingleType_02()
        {
            List<IComparable> testList = new List<IComparable>();
            testList.Add(int.Parse("1"));
            testList.Add(int.Parse("2"));
            testList.Add(int.Parse("3"));
            testList.Add(int.Parse("4"));
            Assert.IsTrue(testList.HasElementsOfSingleType());
        }

        [Test]
        public void HasElementsOfSingleType_03()
        {
            List<IComparable> testList = new List<IComparable>();
            testList.Add(int.Parse("1"));
            testList.Add(int.Parse("2"));
            testList.Add(int.Parse("3"));
            testList.Add(float.Parse("4.5"));
            Assert.IsFalse(testList.HasElementsOfSingleType());
        }

        [Test]
        public void HasElementsOfSingleType_04()
        {
            List<IComparable> testList = new List<IComparable>();
            testList.Add(int.Parse("1"));
            testList.Add(int.Parse("2"));
            testList.Add(int.Parse("3"));
            testList.Add("aString");
            Assert.IsFalse(testList.HasElementsOfSingleType());
        }

        [Test]
        public void IsEmpty_01()
        {
            List<int> list = new List<int>();
            Assert.IsTrue(list.IsEmpty());
        }

        [Test]
        public void IsEmpty_02()
        {
            List<int> list = new List<int>();
            list.Add(17);
            Assert.IsFalse(list.IsEmpty());
        }

        [Test]
        public void SubArrayT_01()
        {
            byte[] inputArray = { 1, 3, 5, 7, 9 };
            byte[] outputArray = inputArray.SubArray(0, inputArray.Length);
            byte[] expectedArray = inputArray;
            Assert.AreEqual(expected: expectedArray, actual: outputArray);
        }

        [Test]
        public void SubArrayT_02()
        {
            byte[] inputArray = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            byte[] outputArray = inputArray.SubArray(3, 4);
            byte[] expectedArray = { 4, 5, 6, 7 };
            Assert.AreEqual(expected: expectedArray, actual: outputArray);
        }

        [Test]
        public void SubArrayT_03()
        {
            byte[] inputArray = { 1, 2, 3 };
            Assert.Throws<ArgumentException>(() => inputArray.SubArray(1, 3));
        }

        [Test]
        public void RemoveTrailingSpaceCharacter_01()
        {
            string output = "123 ".RemoveTrailingSpaceCharacter();
            Assert.AreEqual(expected: "123", actual: output);
        }

        [Test]
        public void RemoveTrailingSpaceCharacter_02()
        {
            string output = "".RemoveTrailingSpaceCharacter();
            Assert.AreEqual(expected: "", actual: output);
        }

        [Test]
        public void RemoveTrailingSpaceCharacter_03()
        {
            string output = "123456".RemoveTrailingSpaceCharacter();
            Assert.AreEqual(expected: "123456", actual: output);
        }

        [Test]
        public void GetStringRepresentationHex_01()
        {
            byte[] input = { 0x12, 0xAB, 1 };
            string output = input.GetStringRepresentationHex();
            Assert.AreEqual(expected: "12 AB 01", actual: output);
        }

        [Test]
        public void GetStringRepresentationHex_02()
        {
            byte[] input = { };
            string output = input.GetStringRepresentationHex();
            Assert.AreEqual(expected: "", actual: output);
        }

        [Test]
        public void GetStringRepresentationDec_01()
        {
            byte[] input = { 0x12, 0xAB, 1, 0xFF };
            string output = input.GetStringRepresentationDec();
            Assert.AreEqual(expected: "18 171 1 255", actual: output);
        }

        [Test]
        public void GetStringRepresentationDec_02()
        {
            byte[] input = { };
            string output = input.GetStringRepresentationDec();
            Assert.AreEqual(expected: "", actual: output);
        }

        [Test]
        public void CombineWith_01()
        {
            byte[] first = { 0x12, 0xAB, 1 };
            byte[] second = { 2, 3, 4, 5 };
            byte[] output = first.CombineWith(second);
            byte[] expected = { 0x12, 0xAB, 1, 2, 3, 4, 5 };
            Assert.AreEqual(expected: expected, actual: output);
        }

        [Test]
        public void CombineWith_02()
        {
            byte[] first = { };
            byte[] second = { };
            byte[] output = first.CombineWith(second);
            byte[] expected = { };
            Assert.AreEqual(expected: expected, actual: output);
        }

        [Test]
        public void ConcatenateAll_01()
        {
            byte[] first = { };
            byte[] second = { };
            byte[] third = { };
            byte[][] jaggedArray = { first, second, third };
            byte[] output = jaggedArray.ConcatenateAll();
            byte[] expected = { };
            Assert.AreEqual(expected: expected, actual: output);
        }

        [Test]
        public void ConcatenateAll_02()
        {
            byte[] first = { 1, 2, 3, 4, 5 };
            byte[] second = { 10, 11, 12 };
            byte[] third = { 100, 200 };
            byte[][] jaggedArray = { first, second, third };
            byte[] output = jaggedArray.ConcatenateAll();
            byte[] expected = { 1, 2, 3, 4, 5, 10, 11, 12, 100, 200 };
            Assert.AreEqual(expected: expected, actual: output);
        }

        [Test]
        public void HasHexPrefix_01()
        {
            Assert.IsTrue("0x1".HasHexPrefix());
        }

        [Test]
        public void HasHexPrefix_02()
        {
            Assert.IsTrue("0x".HasHexPrefix());
        }

        [Test]
        public void HasHexPrefix_03()
        {
            Assert.IsFalse("x".HasHexPrefix());
        }

        [Test]
        public void TryConvertToUInt32_01()
        {
            Assert.IsTrue("12345".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: (UInt32)12345, result);
        }

        [Test]
        public void TryConvertToUInt32_02()
        {
            Assert.IsTrue("0xFFFFFFFF".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: UInt32.MaxValue, result);
        }

        [Test]
        public void TryConvertToUInt32_03()
        {
            Assert.IsTrue("000".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt32_04()
        {
            Assert.IsFalse("0x100000000".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt32_05()
        {
            Assert.IsFalse("123.456".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt32_06()
        {
            Assert.IsFalse("asdf".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt32_07()
        {
            Assert.IsTrue("0x123456".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 1193046, result);
        }

        [Test]
        public void TryConvertToUInt32_08()
        {
            Assert.IsFalse("0x123456   ".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt32_09()
        {
            Assert.IsFalse("    0x123456".TryConvertToUInt32(out UInt32 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_01()
        {
            Assert.IsTrue("12345".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: (UInt32)12345, result);
        }

        [Test]
        public void TryConvertToUInt16_02()
        {
            Assert.IsTrue("0xFFFF".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: UInt16.MaxValue, result);
        }

        [Test]
        public void TryConvertToUInt16_03()
        {
            Assert.IsTrue("000".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_04()
        {
            Assert.IsFalse("0x10000".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_05()
        {
            Assert.IsFalse("123.456".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_06()
        {
            Assert.IsFalse("asdf".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_07()
        {
            Assert.IsTrue("0x1234".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 4660, result);
        }

        [Test]
        public void TryConvertToUInt16_08()
        {
            Assert.IsFalse("0x12 a".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_09()
        {
            Assert.IsFalse("0x12         ".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToUInt16_10()
        {
            Assert.IsFalse("       0x12".TryConvertToUInt16(out UInt16 result));
            Assert.AreEqual(expected: 0, result);
        }


        [Test]
        public void TryConvertToByte_01()
        {
            Assert.IsTrue("100".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: (UInt32)100, result);
        }

        [Test]
        public void TryConvertToByte_02()
        {
            Assert.IsTrue("0xFF".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: byte.MaxValue, result);
        }

        [Test]
        public void TryConvertToByte_03()
        {
            Assert.IsTrue("000".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToByte_04()
        {
            Assert.IsFalse("0x100".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToByte_05()
        {
            Assert.IsFalse("123.456".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToByte_06()
        {
            Assert.IsFalse("asdf".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 0, result);
        }

        [Test]
        public void TryConvertToByte_07()
        {
            Assert.IsTrue("0xCD".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 205, result);
        }

        [Test]
        public void TryConvertToByte_08()
        {
            Assert.IsFalse("0xCD.12".TryConvertToByte(out byte result));
            Assert.AreEqual(expected: 0, result);
        }
        [Test]
        public void TryConvertToFloat_01()
        {
            Assert.IsTrue("123.456".TryConvertToFloat(out float result));
            Assert.AreEqual(expected: (double)123.456, (double)result, delta: 0.0001);
        }

        [Test]
        public void TryConvertToFloat_02()
        {
            Assert.IsTrue("0".TryConvertToFloat(out float result));
            Assert.AreEqual(expected: (double)0, (double)result, delta: 0.0000000001);
        }

        [Test]
        public void TryConvertToFloat_03()
        {
            Assert.IsTrue("1.23456789e-10".TryConvertToFloat(out float result));
            Assert.AreEqual(expected: (double)1.23456789e-10, (double)result, delta: 1e-15);
        }

        [Test]
        public void TryConvertToFloat_04()
        {
            Assert.IsTrue("1.23456789e10".TryConvertToFloat(out float result));
            Assert.AreEqual(expected: (double)1.23456789e10, (double)result, delta: 100);
        }

        [Test]
        public void TryConvertToFloat_05()
        {
            Assert.IsTrue("-1.23456789e10".TryConvertToFloat(out float result));
            Assert.AreEqual(expected: (double)-1.23456789e10, (double)result, delta: 100);
        }

        [Test]
        public void ToHex_01()
        {
            byte input = 0xFF;
            Assert.AreEqual("FF", input.ToHex());
        }
    }
}

