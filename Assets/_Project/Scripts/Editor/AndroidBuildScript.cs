using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WheelGame.EditorTools
{
    /// <summary>One-click release APK build into Builds/.</summary>
    public static class AndroidBuildScript
    {
        private const string OutputPath = "Builds/WheelOfFortune.apk";

        [MenuItem("Tools/Wheel Game/6. Build Android APK", priority = 6)]
        public static void Build()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                EditorUtility.DisplayDialog(
                    "Android module missing",
                    "Install 'Android Build Support' (with SDK & NDK Tools and OpenJDK) via Unity Hub, then retry.",
                    "OK");
                return;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                if (!switched)
                {
                    Debug.LogError("[WheelGame] Could not switch to the Android build target.");
                    return;
                }
            }

            EditorUserBuildSettings.buildAppBundle = false; // plain .apk for sideloading
            Directory.CreateDirectory("Builds");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { WheelGamePaths.GameScene },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[WheelGame] APK built: {OutputPath} ({summary.totalSize / (1024f * 1024f):F1} MB)");
                EditorUtility.RevealInFinder(OutputPath);
            }
            else
            {
                Debug.LogError($"[WheelGame] Build {summary.result}: {summary.totalErrors} error(s). See console above.");
            }
        }
    }
}
