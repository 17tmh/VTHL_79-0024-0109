using NUnit.Framework;
using System.Text;

namespace VthlLibrary.Hs4
{
    [TestFixture]
    public class HlCrcTests
    {
        /// <summary>
        /// Expected results from https://crccalc.com/
        /// Algorithm: CRC-16/XMODEM
        /// </summary>
        [Test]
        [TestCase("123456789", 0x31C3)]
        [TestCase("Kurt Donald Cobain was an American singer, songwriter and artist. He was the guitarist, lead vocalist and primary songwriter of the rock band Nirvana.", 0xAB42)]
        [TestCase("Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum.", 0x6628)]
        public void ShouldReturnExpectedCrc16(string input, int expected)
        {
            var inputAsBytes = Encoding.ASCII.GetBytes(input);
            var result = HL_CRC.CRC16Calculation(inputAsBytes, inputAsBytes.Length);
            Assert.That(result, Is.EqualTo((UInt16)expected));
        }


        /// <summary>
        /// Expected results from https://crccalc.com/
        /// Algorithm: CRC-32
        /// </summary>
        [Test]
        [TestCase("123456789", 0xCBF43926)]
        [TestCase("Kurt Donald Cobain was an American singer, songwriter and artist. He was the guitarist, lead vocalist and primary songwriter of the rock band Nirvana.", 0x94190EE4)]
        [TestCase("Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset sheets containing Lorem Ipsum passages, and more recently with desktop publishing software like Aldus PageMaker including versions of Lorem Ipsum.", 0x8528081E)]
        public void ShouldReturnExpectedCrc32(string input, UInt32 expected)
        {
            var inputAsBytes = Encoding.ASCII.GetBytes(input);
            var result = HL_CRC.CRC32Calculation(inputAsBytes);
            Assert.That(result, Is.EqualTo(expected));
        }

        private string UInt16ToFourDigitHex(UInt16 value) => value.ToString("X4");
        private string UInt32ToEightDigitHex(UInt32 value) => value.ToString("X8");

    }
}
