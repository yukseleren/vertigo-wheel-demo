using System;

namespace WheelGame.Core
{
    /// <summary>Default production randomness backed by <see cref="System.Random"/>.</summary>
    public sealed class SystemRandomProvider : IRandomProvider
    {
        private readonly Random _random;

        public SystemRandomProvider() => _random = new Random();

        /// <summary>Seeded constructor kept for reproducible debugging sessions.</summary>
        public SystemRandomProvider(int seed) => _random = new Random(seed);

        public float NextFloat01() => (float)_random.NextDouble();

        public float Range(float minInclusive, float maxExclusive) =>
            minInclusive + NextFloat01() * (maxExclusive - minInclusive);
    }
}
