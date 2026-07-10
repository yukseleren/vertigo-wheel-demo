using System.Collections.Generic;
using WheelGame.Core;

namespace WheelGame.Core.Tests
{
    /// <summary>Deterministic random source: returns a scripted sequence of values.</summary>
    public sealed class FakeRandomProvider : IRandomProvider
    {
        private readonly Queue<float> _values;

        public FakeRandomProvider(params float[] values) => _values = new Queue<float>(values);

        public float NextFloat01() => _values.Count > 0 ? _values.Dequeue() : 0f;

        public float Range(float minInclusive, float maxExclusive) =>
            minInclusive + NextFloat01() * (maxExclusive - minInclusive);
    }
}
