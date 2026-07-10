using System.Collections.Generic;

namespace WheelGame.Core
{
    /// <summary>Chooses which slice the wheel will land on before the animation starts.</summary>
    public interface ISpinResultSelector
    {
        /// <summary>Returns the index of the winning slice given per-slice weights.</summary>
        int SelectIndex(IReadOnlyList<float> weights);
    }
}
