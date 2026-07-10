using NUnit.Framework;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    public sealed class CurrencyWalletTests
    {
        [Test]
        public void TrySpend_SucceedsWithSufficientBalance()
        {
            var wallet = new CurrencyWallet(100);
            Assert.IsTrue(wallet.TrySpend(25));
            Assert.AreEqual(75, wallet.Gold);
        }

        [Test]
        public void TrySpend_FailsWithoutTouchingBalance()
        {
            var wallet = new CurrencyWallet(10);
            Assert.IsFalse(wallet.TrySpend(25));
            Assert.AreEqual(10, wallet.Gold);
        }

        [Test]
        public void Changed_FiresOnAddAndSpend()
        {
            var wallet = new CurrencyWallet(50);
            long lastReported = -1;
            wallet.Changed += gold => lastReported = gold;

            wallet.Add(10);
            Assert.AreEqual(60, lastReported);

            wallet.TrySpend(60);
            Assert.AreEqual(0, lastReported);
        }

        [Test]
        public void CanAfford_MatchesBalance()
        {
            var wallet = new CurrencyWallet(25);
            Assert.IsTrue(wallet.CanAfford(25));
            Assert.IsFalse(wallet.CanAfford(26));
        }
    }
}
