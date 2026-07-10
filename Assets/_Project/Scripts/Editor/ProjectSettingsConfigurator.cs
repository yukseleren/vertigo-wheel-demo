using UnityEditor;
using UnityEngine;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Applies the player settings the demo needs (portrait Android app,
    /// IL2CPP + ARM64 so it installs on every modern phone). Kept as code so the
    /// whole project configuration is reviewable and reproducible.
    /// </summary>
    public static class ProjectSettingsConfigurator
    {
        [MenuItem("Tools/Wheel Game/5. Configure Player Settings", priority = 5)]
        public static void Apply()
        {
            PlayerSettings.companyName = "ErenSen";
            PlayerSettings.productName = "Wheel Of Fortune";
            PlayerSettings.bundleVersion = "1.0.0";

            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.erensen.wheeloffortune");
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;

            // Portrait only, like the reference game.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // IL2CPP + both ARM ABIs: required for 64-bit-only devices.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

            EditorSettings.spritePackerMode = SpritePackerMode.AlwaysOnAtlas;

            AssetDatabase.SaveAssets();
            Debug.Log("[WheelGame] Player settings configured (Android, portrait, IL2CPP ARMv7+ARM64).");
        }

        /// <summary>Fallback for machines without the NDK: Mono builds ARMv7-only APKs.</summary>
        [MenuItem("Tools/Wheel Game/Extras/Use Mono Scripting Backend (ARMv7 only)", priority = 40)]
        public static void UseMono()
        {
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7;
            Debug.LogWarning("[WheelGame] Mono backend set. Note: 64-bit-only phones cannot install ARMv7-only APKs.");
        }
    }
}
