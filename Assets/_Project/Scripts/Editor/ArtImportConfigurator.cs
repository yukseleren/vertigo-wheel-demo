using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Enforces sprite import settings for everything under the Art folder:
    /// Sprite (2D and UI), FullRect mesh, no mipmaps, and 9-slice borders for
    /// every scalable sprite so Image components can use Sliced mode.
    /// Runs automatically on import and on demand from the Tools menu.
    /// </summary>
    public sealed class ArtImportConfigurator : AssetPostprocessor
    {
        /// <summary>Border = (left, bottom, right, top) in source pixels.</summary>
        private static readonly Dictionary<string, Vector4> SliceBorders = new Dictionary<string, Vector4>
        {
            { "UI_button_grey_standard", new Vector4(16, 18, 16, 18) },
            { "UI_button_orange_standard", new Vector4(16, 18, 16, 18) },
            { "ui_card_frame_12px_neutral", new Vector4(24, 24, 24, 24) },
            { "ui_card_frame_4px_zone", new Vector4(10, 10, 10, 10) },
            { "ui_card_frame_gardient", new Vector4(24, 24, 24, 24) },
            { "ui_card_panel_zone_bg", new Vector4(12, 12, 12, 12) },
            { "ui_card_panel_zone_coming", new Vector4(12, 12, 12, 12) },
            { "ui_card_panel_zone_current", new Vector4(12, 12, 12, 12) },
            { "ui_card_panel_zone_current_white", new Vector4(12, 12, 12, 12) },
            { "ui_card_panel_zone_super", new Vector4(12, 12, 12, 12) },
            { "ui_card_panel_zone_white", new Vector4(12, 12, 12, 12) },
            { "ui_card_zone_map_frame", new Vector4(16, 16, 16, 16) },
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(WheelGamePaths.ArtFolder))
                return;

            Apply((TextureImporter)assetImporter);
        }

        [MenuItem("Tools/Wheel Game/1. Reimport Art With Sprite Settings", priority = 1)]
        public static void ReimportAll()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { WheelGamePaths.ArtFolder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Apply(importer);
                importer.SaveAndReimport();
            }

            AssetDatabase.Refresh();
            Debug.Log($"[WheelGame] Reimported {guids.Length} art textures with sprite settings.");
        }

        private static void Apply(TextureImporter importer)
        {
            string fileName = Path.GetFileNameWithoutExtension(importer.assetPath);

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.maxTextureSize = fileName == "star_flash_alpha" ? 2048 : 1024;

            if (SliceBorders.TryGetValue(fileName, out Vector4 border))
                importer.spriteBorder = border;

            // FullRect keeps sliced sprites and simple gradients artifact-free.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
