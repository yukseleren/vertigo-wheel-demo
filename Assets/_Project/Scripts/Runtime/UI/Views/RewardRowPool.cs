using System.Collections.Generic;
using UnityEngine;
using WheelGame.Core;

namespace WheelGame.UI.Views
{
    /// <summary>
    /// Single pooled-row renderer shared by the collected panel and the cash-out
    /// popup, so the pooling mechanism exists exactly once.
    /// </summary>
    internal static class RewardRowPool
    {
        public static void Render(
            List<RewardRowView> pool,
            RewardRowView prefab,
            RectTransform parent,
            IReadOnlyList<RewardStack> stacks)
        {
            while (pool.Count < stacks.Count)
                pool.Add(Object.Instantiate(prefab, parent));

            for (int i = 0; i < pool.Count; i++)
            {
                bool active = i < stacks.Count;
                pool[i].gameObject.SetActive(active);
                if (active)
                    pool[i].Bind(stacks[i]);
            }
        }
    }
}
