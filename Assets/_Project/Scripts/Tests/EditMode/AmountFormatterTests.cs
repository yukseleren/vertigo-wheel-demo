using NUnit.Framework;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    public sealed class AmountFormatterTests
    {
        [TestCase(0L, "0")]
        [TestCase(999L, "999")]
        [TestCase(1000L, "1K")]
        [TestCase(1500L, "1.5K")]
        [TestCase(1999L, "1.9K")]  // truncated, never rounded up
        [TestCase(15000L, "15K")]
        [TestCase(300000L, "300K")]
        [TestCase(1000000L, "1M")]
        [TestCase(2500000L, "2.5M")]
        [TestCase(1200000000L, "1.2B")]
        public void Format_ProducesCompactLabels(long amount, string expected) =>
            Assert.AreEqual(expected, AmountFormatter.Format(amount));

        [Test]
        public void Format_HandlesNegativeAmounts() =>
            Assert.AreEqual("-1.5K", AmountFormatter.Format(-1500));
    }
}
