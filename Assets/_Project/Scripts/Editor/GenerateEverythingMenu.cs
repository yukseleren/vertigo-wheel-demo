using UnityEditor;
using UnityEngine;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// One-click project bootstrap: art import settings, data assets, sprite
    /// atlas, the full game scene and player settings, in the right order.
    /// </summary>
    public static class GenerateEverythingMenu
    {
        [MenuItem("Tools/Wheel Game/0. Generate Everything", priority = 0)]
        public static void GenerateEverything()
        {
            ArtImportConfigurator.ReimportAll();
            DataAssetGenerator.Generate();
            AtlasGenerator.Generate();
            SceneGenerator.Generate();
            ProjectSettingsConfigurator.Apply();
            Debug.Log("[WheelGame] Project bootstrap complete. Open Assets/_Project/Scenes/scene_game.unity and press Play.");
        }
    }
}
