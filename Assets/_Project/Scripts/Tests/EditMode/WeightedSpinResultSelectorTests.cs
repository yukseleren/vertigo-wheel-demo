using System;
using NUnit.Framework;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    public sealed class WeightedSpinResultSelectorTests
    {
        [Test]
        public void SelectIndex_PicksSliceMatchingRoll()
        {
            // Weights 1,1,1,1 — roll 0.6 * 4 = 2.4 lands inside slice index 2.
            var selector = new WeightedSpinResultSelector(new FakeRandomProvider(0.6f));
            int index = selector.SelectIndex(new[] { 1f, 1f, 1f, 1f });
            Assert.AreEqual(2, index);
        }

        [Test]
        public void SelectIndex_HonorsUnevenWeights()
        {
            // Weights 3,1: rolls below 0.75 pick 0, above pick 1.
            Assert.AreEqual(0, new WeightedSpinResultSelector(new FakeRandomProvider(0.7f)).SelectIndex(new[] { 3f, 1f }));
            Assert.AreEqual(1, new WeightedSpinResultSelector(new FakeRandomProvider(0.8f)).SelectIndex(new[] { 3f, 1f }));
        }

        [Test]
        public void SelectIndex_SkipsZeroAndNegativeWeights()
        {
            var selector = new WeightedSpinResultSelector(new FakeRandomProvider(0.01f));
            int index = selector.SelectIndex(new[] { 0f, -5f, 2f });
            Assert.AreEqual(2, index);
        }

        [Test]
        public void SelectIndex_RollAtUpperEdgeStillReturnsValidSlice()
        {
            var selector = new WeightedSpinResultSelector(new FakeRandomProvider(0.9999999f));
            int index = selector.SelectIndex(new[] { 1f, 1f });
            Assert.That(index, Is.InRange(0, 1));
        }

        [Test]
        public void SelectIndex_ThrowsWithoutAnyPositiveWeight() =>
            Assert.Throws<ArgumentException>(() =>
                new WeightedSpinResultSelector(new FakeRandomProvider(0.5f)).SelectIndex(new[] { 0f, 0f }));

        [Test]
        public void SelectIndex_ThrowsOnEmptyInput() =>
            Assert.Throws<ArgumentException>(() =>
                new WeightedSpinResultSelector(new FakeRandomProvider(0.5f)).SelectIndex(Array.Empty<float>()));
    }
}
