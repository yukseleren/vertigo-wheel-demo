using System;
using NUnit.Framework;
using UnityEngine;
using WheelGame.Core;
using WheelGame.Core.Data;

namespace WheelGame.Core.Tests
{
    public sealed class RewardInventoryTests
    {
        private RewardDefinition _cash;
        private RewardDefinition _gold;

        [SetUp]
        public void SetUp()
        {
            _cash = ScriptableObject.CreateInstance<RewardDefinition>();
            _gold = ScriptableObject.CreateInstance<RewardDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_cash);
            UnityEngine.Object.DestroyImmediate(_gold);
        }

        [Test]
        public void Add_AccumulatesPerDefinition()
        {
            var inventory = new RewardInventory();
            inventory.Add(_cash, 100);
            inventory.Add(_cash, 50);
            inventory.Add(_gold, 10);

            Assert.AreEqual(150, inventory.AmountOf(_cash));
            Assert.AreEqual(10, inventory.AmountOf(_gold));
        }

        [Test]
        public void Snapshot_PreservesFirstCollectedOrder()
        {
            var inventory = new RewardInventory();
            inventory.Add(_gold, 5);
            inventory.Add(_cash, 100);
            inventory.Add(_gold, 5);

            var snapshot = inventory.Snapshot();
            Assert.AreEqual(2, snapshot.Count);
            Assert.AreEqual(_gold, snapshot[0].Definition);
            Assert.AreEqual(10, snapshot[0].Amount);
            Assert.AreEqual(_cash, snapshot[1].Definition);
        }

        [Test]
        public void Clear_EmptiesEverythingAndNotifies()
        {
            var inventory = new RewardInventory();
            inventory.Add(_cash, 100);

            int notifications = 0;
            inventory.Changed += () => notifications++;
            inventory.Clear();

            Assert.IsTrue(inventory.IsEmpty);
            Assert.AreEqual(0, inventory.AmountOf(_cash));
            Assert.AreEqual(1, notifications);
        }

        [Test]
        public void Clear_OnEmptyInventoryDoesNotNotify()
        {
            var inventory = new RewardInventory();
            int notifications = 0;
            inventory.Changed += () => notifications++;
            inventory.Clear();
            Assert.AreEqual(0, notifications);
        }

        [Test]
        public void Add_RejectsInvalidInput()
        {
            var inventory = new RewardInventory();
            Assert.Throws<ArgumentNullException>(() => inventory.Add(null, 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Add(_cash, 0));
        }
    }
}
