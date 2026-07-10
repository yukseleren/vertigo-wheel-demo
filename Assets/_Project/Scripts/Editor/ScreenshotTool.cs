using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Captures the Game view into Screenshots/ — set the Game view aspect to
    /// 9:20, 9:16 and 3:4 (portrait variants of the required ratios) and capture
    /// one shot per aspect while in Play mode.
    /// </summary>
    public static class ScreenshotTool
    {
        [MenuItem("Tools/Wheel Game/8. Capture Screenshot", priority = 8)]
        public static void Capture()
        {
            Directory.CreateDirectory("Screenshots");
            string file = $"Screenshots/shot_{DateTime.Now:yyyyMMdd_HHmmss}_{Screen.width}x{Screen.height}.png";
            ScreenCapture.CaptureScreenshot(file);
            Debug.Log($"[WheelGame] Screenshot queued: {file} (written after the current frame renders; " +
                      "enter Play mode for reliable captures).");
        }
    }
}
