using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Packs all UI art into one SpriteAtlas so the whole screen renders in a
    /// handful of draw calls. The 2048px flash texture stays out (it would waste
    /// most of a page on empty alpha).
    /// </summary>
    public static class AtlasGenerator
    {
        private static readonly HashSet<string> Excluded = new HashSet<string>
        {
            "star_flash_alpha",
            "ui_vfx_offer_shine",
        };

        [MenuItem("Tools/Wheel Game/3. Generate Sprite Atlas", priority = 3)]
        public static void Generate()
        {
            EditorSettings.spritePackerMode = SpritePackerMode.AlwaysOnAtlas;

            var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(WheelGamePaths.MainAtlas);
            bool isNew = atlas == null;
            if (isNew)
                atlas = new SpriteAtlas();

            atlas.SetIncludeInBuild(true);
            atlas.SetPackingSettings(new SpriteAtlasPackingSettings
            {
                enableRotation = false,
                enableTightPacking = false,
                padding = 4,
            });
            atlas.SetTextureSettings(new SpriteAtlasTextureSettings
            {
                readable = false,
                generateMipMaps = false,
                filterMode = FilterMode.Bilinear,
            });

            // Replace packables with the current art set.
            UnityEngine.Object[] existing = atlas.GetPackables();
            if (existing != null && existing.Length > 0)
                atlas.Remove(existing);

            var packables = new List<UnityEngine.Object>();
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { WheelGamePaths.ArtFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Excluded.Contains(Path.GetFileNameWithoutExtension(path)))
                    continue;

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture != null)
                    packables.Add(texture);
            }

            atlas.Add(packables.ToArray());

            if (isNew)
                AssetDatabase.CreateAsset(atlas, WheelGamePaths.MainAtlas);
            EditorUtility.SetDirty(atlas);
            AssetDatabase.SaveAssets();

            SpriteAtlasUtility.PackAtlases(new[] { atlas }, EditorUserBuildSettings.activeBuildTarget);
            Debug.Log($"[WheelGame] Sprite atlas packed with {packables.Count} textures.");
        }
    }
}
