namespace WheelGame.Core
{
    /// <summary>
    /// Abstraction over randomness so gameplay logic stays deterministic in tests.
    /// </summary>
    public interface IRandomProvider
    {
        /// <summary>Random value in [0, 1).</summary>
        float NextFloat01();

        /// <summary>Random value in [minInclusive, maxExclusive).</summary>
        float Range(float minInclusive, float maxExclusive);
    }
}
