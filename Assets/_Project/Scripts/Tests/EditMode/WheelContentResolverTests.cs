using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using WheelGame.Core;
using WheelGame.Core.Data;

namespace WheelGame.Core.Tests
{
    public sealed class WheelContentResolverTests
    {
        private RewardDefinition _cash;
        private RewardDefinition _bomb;
        private WheelConfig _wheel;

        [SetUp]
        public void SetUp()
        {
            _cash = ScriptableObject.CreateInstance<RewardDefinition>();
            _cash.SetEditorData("cash", "Cash", null, isBomb: false);

            _bomb = ScriptableObject.CreateInstance<RewardDefinition>();
            _bomb.SetEditorData("bomb", "Bomb", null, isBomb: true);

            _wheel = ScriptableObject.CreateInstance<WheelConfig>();
            _wheel.SetEditorData(ZoneKind.Normal, "TEST", Color.white, null, null,
                new List<WheelSliceEntry>
                {
                    new WheelSliceEntry(_cash, 100, 50, 1f),
                    new WheelSliceEntry(_bomb, 0, 0, 2f),
                });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_wheel);
            Object.DestroyImmediate(_cash);
            Object.DestroyImmediate(_bomb);
        }

        [Test]
        public void Resolve_Zone1_UsesBaseAmounts()
        {
            var slices = new WheelContentResolver().Resolve(_wheel, 1);
            Assert.AreEqual(100, slices[0].Amount);
        }

        [Test]
        public void Resolve_ScalesLinearlyWithZone()
        {
            var slices = new WheelContentResolver().Resolve(_wheel, 7);
            // 100 + 50 * (7 - 1)
            Assert.AreEqual(400, slices[0].Amount);
        }

        [Test]
        public void Resolve_MarksBombAndKeepsItAmountless()
        {
            var slices = new WheelContentResolver().Resolve(_wheel, 12);
            Assert.IsTrue(slices[1].IsBomb);
            Assert.AreEqual(0, slices[1].Amount);
        }

        [Test]
        public void Resolve_PassesWeightsThrough()
        {
            var slices = new WheelContentResolver().Resolve(_wheel, 3);
            Assert.AreEqual(1f, slices[0].Weight);
            Assert.AreEqual(2f, slices[1].Weight);
        }
    }
}
