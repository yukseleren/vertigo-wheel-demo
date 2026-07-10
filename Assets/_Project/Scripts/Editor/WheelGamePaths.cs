namespace WheelGame.EditorTools
{
    /// <summary>Asset paths shared by every generator so nothing drifts.</summary>
    public static class WheelGamePaths
    {
        public const string ArtFolder = "Assets/_Project/Art";
        public const string DataFolder = "Assets/_Project/Data";
        public const string RewardsFolder = "Assets/_Project/Data/Rewards";
        public const string WheelsFolder = "Assets/_Project/Data/Wheels";
        public const string PrefabsFolder = "Assets/_Project/Prefabs";
        public const string ScenesFolder = "Assets/_Project/Scenes";
        public const string AtlasFolder = "Assets/_Project/Atlases";

        public const string GameConfigAsset = DataFolder + "/game_config.asset";
        public const string GameScene = ScenesFolder + "/scene_game.unity";
        public const string MainAtlas = AtlasFolder + "/ui_atlas_main.spriteatlas";

        public const string SlicePrefab = PrefabsFolder + "/ui_item_wheel_slice.prefab";
        public const string ZoneChipPrefab = PrefabsFolder + "/ui_item_zone.prefab";
        public const string RewardRowPrefab = PrefabsFolder + "/ui_item_reward.prefab";

        public static string Art(string fileName) => $"{ArtFolder}/{fileName}";
    }
}
