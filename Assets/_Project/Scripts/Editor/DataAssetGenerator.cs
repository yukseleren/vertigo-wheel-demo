using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using WheelGame.Core;
using WheelGame.Core.Data;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Creates (or refreshes) every ScriptableObject the game needs: one
    /// RewardDefinition per reward, the three wheel tiers with their editable
    /// slice tables, and the master GameConfig. Safe to run repeatedly.
    /// </summary>
    public static class DataAssetGenerator
    {
        private readonly struct RewardSpec
        {
            public readonly string FileName;
            public readonly string DisplayName;
            public readonly string IconFile;
            public readonly bool IsBomb;

            public RewardSpec(string fileName, string displayName, string iconFile, bool isBomb = false)
            {
                FileName = fileName;
                DisplayName = displayName;
                IconFile = iconFile;
                IsBomb = isBomb;
            }
        }

        private static readonly RewardSpec[] Rewards =
        {
            new RewardSpec("reward_bomb", "Bomb", "ui_card_icon_death.png", true),
            new RewardSpec("reward_cash", "Cash", "UI_icon_cash.png"),
            new RewardSpec("reward_gold", "Gold", "UI_icon_gold.png"),
            new RewardSpec("reward_grenade_m26", "M26 Grenade", "ui_icon_render_cons_grenade_m26.png"),
            new RewardSpec("reward_grenade_m67", "M67 Grenade", "ui_icon_render_cons_grenade_m67.png"),
            new RewardSpec("reward_molotov", "Molotov", "ui_icon_render_t_cons_molotov.png"),
            new RewardSpec("reward_health_neurostim", "Neurostim", "ui_icon_render_cons_healthshot_2_neurostim.png"),
            new RewardSpec("reward_points_pistol", "Pistol Points", "UI_Icons_Pistol_Points.png"),
            new RewardSpec("reward_points_smg", "SMG Points", "UI_Icons_SMG_Points.png"),
            new RewardSpec("reward_points_rifle", "Rifle Points", "UI_Icons_Rifle_Points.png"),
            new RewardSpec("reward_points_shotgun", "Shotgun Points", "UI_Icons_Shotgun_Points.png"),
            new RewardSpec("reward_points_armor", "Armor Points", "UI_Icons_Armor_Points.png"),
            new RewardSpec("reward_points_vest", "Vest Points", "UI_Icons_Vest_Points.png"),
            new RewardSpec("reward_chest_silver", "Silver Chest", "UI_icon_chest_silver_nolight.png"),
            new RewardSpec("reward_chest_gold", "Gold Chest", "UI_icon_chest_gold_nolight.png"),
            new RewardSpec("reward_chest_super", "Super Chest", "UI_icon_chest_super_nolight.png"),
            new RewardSpec("reward_skin_tier3_smg", "Tier 3 SMG", "UI_Icon_Renders_tier3_smg.png"),
            new RewardSpec("reward_skin_tier3_sniper", "Tier 3 Sniper", "UI_Icon_Renders_tier3_sniper.png"),
            new RewardSpec("reward_skin_tier3_shotgun", "Tier 3 Shotgun", "UI_Icon_Renders_tier3_shotgun.png"),
            new RewardSpec("reward_cosmetic_aviator", "Aviator Glasses", "ui_icon_aviator_glasses_easter.png"),
            new RewardSpec("reward_cosmetic_pumpkin", "Pumpkin Helmet", "ui_icon_helmet_pumpkin.png"),
        };

        [MenuItem("Tools/Wheel Game/2. Generate Data Assets", priority = 2)]
        private static void GenerateMenuItem() => Generate();

        public static GameConfig Generate()
        {
            EnsureFolders();

            var rewards = new Dictionary<string, RewardDefinition>();
            foreach (RewardSpec spec in Rewards)
            {
                var asset = LoadOrCreate<RewardDefinition>($"{WheelGamePaths.RewardsFolder}/{spec.FileName}.asset");
                asset.SetEditorData(spec.FileName, spec.DisplayName, LoadIcon(spec.IconFile), spec.IsBomb);
                EditorUtility.SetDirty(asset);
                rewards.Add(spec.FileName, asset);
            }

            WheelConfig bronze = BuildWheel(
                "wheel_bronze", ZoneKind.Normal, "BRONZE SPIN", new Color(0.87f, 0.58f, 0.29f),
                "ui_spin_bronze_base.png", "ui_spin_bronze_indicator.png",
                new List<WheelSliceEntry>
                {
                    new WheelSliceEntry(rewards["reward_cash"], 100, 50, 1f),
                    new WheelSliceEntry(rewards["reward_gold"], 15, 5, 1f),
                    new WheelSliceEntry(rewards["reward_grenade_m26"], 1, 1, 1f),
                    new WheelSliceEntry(rewards["reward_points_pistol"], 60, 30, 1f),
                    new WheelSliceEntry(rewards["reward_bomb"], 0, 0, 1f),
                    new WheelSliceEntry(rewards["reward_molotov"], 1, 1, 1f),
                    new WheelSliceEntry(rewards["reward_points_smg"], 60, 30, 1f),
                    new WheelSliceEntry(rewards["reward_points_armor"], 50, 25, 1f),
                });

            WheelConfig silver = BuildWheel(
                "wheel_silver", ZoneKind.Safe, "SILVER SPIN", new Color(0.82f, 0.85f, 0.9f),
                "ui_spin_silver_base.png", "ui_spin_silver_indicator.png",
                new List<WheelSliceEntry>
                {
                    new WheelSliceEntry(rewards["reward_chest_silver"], 1, 0, 0.8f),
                    new WheelSliceEntry(rewards["reward_cash"], 300, 150, 1f),
                    new WheelSliceEntry(rewards["reward_gold"], 40, 10, 1f),
                    new WheelSliceEntry(rewards["reward_grenade_m67"], 2, 1, 1f),
                    new WheelSliceEntry(rewards["reward_health_neurostim"], 2, 1, 1f),
                    new WheelSliceEntry(rewards["reward_points_rifle"], 120, 40, 1f),
                    new WheelSliceEntry(rewards["reward_points_shotgun"], 120, 40, 1f),
                    new WheelSliceEntry(rewards["reward_points_vest"], 100, 35, 1f),
                });

            WheelConfig golden = BuildWheel(
                "wheel_golden", ZoneKind.Super, "GOLDEN SPIN", new Color(0.96f, 0.73f, 0.24f),
                "ui_spin_golden_base.png", "ui_spin_golden_indicator.png",
                new List<WheelSliceEntry>
                {
                    new WheelSliceEntry(rewards["reward_chest_super"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_gold"], 500, 100, 1f),
                    new WheelSliceEntry(rewards["reward_skin_tier3_smg"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_cosmetic_aviator"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_chest_gold"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_skin_tier3_sniper"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_cosmetic_pumpkin"], 1, 0, 1f),
                    new WheelSliceEntry(rewards["reward_skin_tier3_shotgun"], 1, 0, 1f),
                });

            var config = LoadOrCreate<GameConfig>(WheelGamePaths.GameConfigAsset);
            config.SetEditorData(bronze, silver, golden, rewards["reward_gold"]);
            EditorUtility.SetDirty(config);

            AssetDatabase.SaveAssets();
            Debug.Log("[WheelGame] Data assets generated/refreshed.");
            return config;
        }

        private static WheelConfig BuildWheel(
            string fileName,
            ZoneKind kind,
            string title,
            Color titleColor,
            string baseSprite,
            string indicatorSprite,
            List<WheelSliceEntry> slices)
        {
            var wheel = LoadOrCreate<WheelConfig>($"{WheelGamePaths.WheelsFolder}/{fileName}.asset");
            wheel.SetEditorData(kind, title, titleColor, LoadIcon(baseSprite), LoadIcon(indicatorSprite), slices);
            EditorUtility.SetDirty(wheel);
            return wheel;
        }

        private static Sprite LoadIcon(string fileName)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WheelGamePaths.Art(fileName));
            if (sprite == null)
                Debug.LogError($"[WheelGame] Sprite not found or not imported as Sprite: {fileName}. " +
                               "Run 'Tools/Wheel Game/1. Reimport Art' first.");
            return sprite;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static void EnsureFolders()
        {
            foreach (string folder in new[]
                     {
                         WheelGamePaths.DataFolder,
                         WheelGamePaths.RewardsFolder,
                         WheelGamePaths.WheelsFolder,
                         WheelGamePaths.PrefabsFolder,
                         WheelGamePaths.ScenesFolder,
                         WheelGamePaths.AtlasFolder,
                     })
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    Directory.CreateDirectory(folder);
                    AssetDatabase.Refresh();
                }
            }
        }
    }
}
