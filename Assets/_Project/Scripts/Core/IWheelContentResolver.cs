using System.Collections.Generic;
using WheelGame.Core.Data;

namespace WheelGame.Core
{
    /// <summary>Turns editor-authored wheel content into zone-scaled slices.</summary>
    public interface IWheelContentResolver
    {
        IReadOnlyList<ResolvedSlice> Resolve(WheelConfig config, int zoneIndex);
    }
}
