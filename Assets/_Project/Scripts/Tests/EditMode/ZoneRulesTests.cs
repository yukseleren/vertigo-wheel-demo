using System;
using NUnit.Framework;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    public sealed class ZoneRulesTests
    {
        private readonly ZoneRules _rules = new ZoneRules(5, 30);

        [TestCase(1, ZoneKind.Normal)]
        [TestCase(4, ZoneKind.Normal)]
        [TestCase(5, ZoneKind.Safe)]
        [TestCase(10, ZoneKind.Safe)]
        [TestCase(29, ZoneKind.Normal)]
        [TestCase(30, ZoneKind.Super)]  // divisible by 5 too: Super must win
        [TestCase(35, ZoneKind.Safe)]
        [TestCase(60, ZoneKind.Super)]
        public void KindOf_ClassifiesZones(int zone, ZoneKind expected) =>
            Assert.AreEqual(expected, _rules.KindOf(zone));

        [Test]
        public void KindOf_RejectsNonPositiveZones() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _rules.KindOf(0));

        [Test]
        public void CanLeave_OnlyOutsideNormalZones()
        {
            Assert.IsFalse(_rules.CanLeave(ZoneKind.Normal));
            Assert.IsTrue(_rules.CanLeave(ZoneKind.Safe));
            Assert.IsTrue(_rules.CanLeave(ZoneKind.Super));
        }

        [Test]
        public void Constructor_RejectsDegenerateIntervals() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new ZoneRules(1, 30));
    }
}
