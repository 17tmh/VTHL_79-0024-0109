using NUnit.Framework;

namespace VthlLibrary.Hs4.Extensions
{
    [TestFixture]
    public class StringExtensionsTests
    {
        [Test]
        [TestCase(@"c:\abc\asdf\zzz.zip", "c:/abc/asdf/zzz.zip")]
        public void ShouldTurnBackwardsSlashesIntoForwardSlashed(string input, string expectedResult)
        {
            Assert.That(input.BackwardToForwardSlash(), Is.EqualTo(expectedResult));
        }
    }
}
