using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WheelGame.Core.Data;
using WheelGame.Gameplay;
using WheelGame.UI;
using WheelGame.UI.Views;
using Object = UnityEngine.Object;

namespace WheelGame.EditorTools
{
    /// <summary>
    /// Builds the entire game scene and its prefabs from code: exact names from
    /// <see cref="UiNames"/>, correct anchors/pivots per aspect requirement,
    /// raycast/maskable hygiene baked in, and every reference wired (AutoBind for
    /// components, SerializedObject for assets). Regenerating replaces the scene.
    /// </summary>
    public static class SceneGenerator
    {
        // Palette
        private static readonly Color BackgroundColor = new Color(0.078f, 0.086f, 0.11f);
        private static readonly Color PanelTint = new Color(0.10f, 0.11f, 0.15f, 0.95f);
        private static readonly Color GoldText = new Color(0.96f, 0.73f, 0.24f);
        private static readonly Color GreyText = new Color(0.73f, 0.75f, 0.79f);

        [MenuItem("Tools/Wheel Game/4. Generate Game Scene", priority = 4)]
        public static void Generate()
        {
            if (!TmpEssentialsReady())
                return;

            var config = AssetDatabase.LoadAssetAtPath<GameConfig>(WheelGamePaths.GameConfigAsset);
            if (config == null)
                config = DataAssetGenerator.Generate();

            WheelSliceView slicePrefab = CreateSlicePrefab();
            ZoneChipView chipPrefab = CreateZoneChipPrefab();
            RewardRowView rowPrefab = CreateRewardRowPrefab();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();
            CreateEventSystem();
            RectTransform safeArea = CreateCanvasWithSafeArea();

            CreateBackground(safeArea);
            CreateHeader(safeArea);
            ZoneProgressView zones = CreateZonesPanel(safeArea);
            RewardsPanelView rewards = CreateCollectedPanel(safeArea);
            WheelView wheel = CreateWheelPanel(safeArea);
            ActionsView actions = CreateActionsPanel(safeArea);
            BombPopupView bombPopup = CreateBombPopup(safeArea);
            CashOutPopupView cashOutPopup = CreateCashOutPopup(safeArea);
            CreateFxLayer(safeArea);

            var installerObject = new GameObject(UiNames.GameInstaller);
            var installer = installerObject.AddComponent<GameInstaller>();

            // Asset references cannot be name-bound; wire them explicitly.
            AssignReference(wheel, "_slicePrefab", slicePrefab);
            AssignReference(zones, "_chipPrefab", chipPrefab);
            AssignReference(rewards, "_rowPrefab", rowPrefab);
            AssignReference(cashOutPopup, "_rowPrefab", rowPrefab);
            AssignReference(installer, "_config", config);

            // Component references resolve by name, exactly like OnValidate does.
            foreach (AutoBoundBehaviour behaviour in Object.FindObjectsOfType<AutoBoundBehaviour>(true))
            {
                AutoBinder.BindAll(behaviour);
                EditorUtility.SetDirty(behaviour);
            }

            // Popups and the leave button start hidden; states control them.
            bombPopup.gameObject.SetActive(false);
            cashOutPopup.gameObject.SetActive(false);
            AutoBinder.FindDeep(actions.transform, UiNames.ButtonActionsLeave).gameObject.SetActive(false);

            Directory.CreateDirectory(WheelGamePaths.ScenesFolder);
            EditorSceneManager.SaveScene(scene, WheelGamePaths.GameScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(WheelGamePaths.GameScene, true) };

            Debug.Log("[WheelGame] Scene generated at " + WheelGamePaths.GameScene);
        }

        // ------------------------------------------------------------------ TMP

        private static bool TmpEssentialsReady()
        {
            const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (File.Exists(settingsPath))
                return true;

            AssetDatabase.ImportPackage(
                "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage",
                false);
            AssetDatabase.Refresh();

            if (File.Exists(settingsPath))
                return true;

            EditorUtility.DisplayDialog(
                "TextMeshPro resources imported",
                "TMP Essential Resources were just imported. Please run 'Generate Game Scene' once more.",
                "OK");
            return false;
        }

        // ------------------------------------------------------------- Prefabs

        private static WheelSliceView CreateSlicePrefab()
        {
            RectTransform root = NewRect(UiNames.ItemWheelSlice, null);
            root.sizeDelta = new Vector2(190f, 190f);
            var view = root.gameObject.AddComponent<WheelSliceView>();

            RectTransform icon = NewRect(UiNames.ImageWheelSliceIcon, root);
            Place(icon, Center, Center, Center, new Vector2(0f, 22f), new Vector2(118f, 118f));
            AddImage(icon, null, Image.Type.Simple);

            RectTransform amount = NewRect(UiNames.TextWheelSliceAmount, root);
            Place(amount, Center, Center, Center, new Vector2(0f, -56f), new Vector2(160f, 44f));
            AddText(amount, "x1", 30f, Color.white, TextAlignmentOptions.Center);

            return SaveViewPrefab(view, WheelGamePaths.SlicePrefab);
        }

        private static ZoneChipView CreateZoneChipPrefab()
        {
            RectTransform root = NewRect(UiNames.ItemZone, null);
            root.sizeDelta = new Vector2(96f, 116f);
            var view = root.gameObject.AddComponent<ZoneChipView>();

            RectTransform background = NewRect(UiNames.ImageZoneChip, root);
            Place(background, Center, Center, Center, Vector2.zero, new Vector2(88f, 108f));
            // maskable stays ON: chips are clipped by the strip's RectMask2D.
            AddImage(background, LoadSprite("ui_card_panel_zone_bg.png"), Image.Type.Sliced, maskable: true);

            RectTransform number = NewRect(UiNames.TextZoneNumber, root);
            Place(number, Center, Center, Center, Vector2.zero, new Vector2(88f, 60f));
            AddText(number, "1", 40f, Color.white, TextAlignmentOptions.Center, maskable: true);

            view.SetEditorSprites(
                LoadSprite("ui_card_panel_zone_bg.png"),
                LoadSprite("ui_card_panel_zone_white.png"),
                LoadSprite("ui_card_panel_zone_super.png"),
                LoadSprite("ui_card_panel_zone_current.png"),
                LoadSprite("ui_card_panel_zone_current_white.png"));

            return SaveViewPrefab(view, WheelGamePaths.ZoneChipPrefab);
        }

        private static RewardRowView CreateRewardRowPrefab()
        {
            RectTransform root = NewRect(UiNames.ItemReward, null);
            root.sizeDelta = new Vector2(192f, 56f);
            var view = root.gameObject.AddComponent<RewardRowView>();

            RectTransform icon = NewRect(UiNames.ImageRewardIcon, root);
            Place(icon, MiddleLeft, MiddleLeft, Center, new Vector2(30f, 0f), new Vector2(48f, 48f));
            // maskable stays ON: rows render under a RectMask2D in both hosts.
            AddImage(icon, null, Image.Type.Simple, maskable: true);

            RectTransform amount = NewRect(UiNames.TextRewardAmount, root);
            Place(amount, MiddleLeft, MiddleLeft, new Vector2(0f, 0.5f), new Vector2(62f, 0f), new Vector2(124f, 48f));
            AddText(amount, "x1", 28f, Color.white, TextAlignmentOptions.MidlineLeft, maskable: true);

            return SaveViewPrefab(view, WheelGamePaths.RewardRowPrefab);
        }

        private static T SaveViewPrefab<T>(T view, string path) where T : MonoBehaviour
        {
            AutoBinder.BindAll(view);
            Directory.CreateDirectory(WheelGamePaths.PrefabsFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(view.gameObject, path);
            Object.DestroyImmediate(view.gameObject);
            return asset.GetComponent<T>();
        }

        // ------------------------------------------------------------ Root rig

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = BackgroundColor;
            camera.orthographic = true;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.AddComponent<AudioListener>();
        }

        private static void CreateEventSystem()
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static RectTransform CreateCanvasWithSafeArea()
        {
            var canvasObject = new GameObject(UiNames.RootCanvas);
            canvasObject.layer = LayerMask.NameToLayer("UI");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            // Required "Expand" canvas mode: never crops on any aspect.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;

            canvasObject.AddComponent<GraphicRaycaster>();

            RectTransform safeArea = NewRect(UiNames.PanelSafeArea, canvasObject.transform);
            StretchFull(safeArea);
            safeArea.gameObject.AddComponent<SafeAreaFitter>();
            return safeArea;
        }

        private static void CreateBackground(RectTransform parent)
        {
            RectTransform background = NewRect(UiNames.ImageBackground, parent);
            StretchFull(background);
            // Color-only image (no sprite): nothing gets stretched or distorted.
            AddImage(background, null, Image.Type.Simple, BackgroundColor);
        }

        // ------------------------------------------------------------- Header

        private static void CreateHeader(RectTransform parent)
        {
            RectTransform header = NewRect(UiNames.PanelHeader, parent);
            Place(header, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 130f));
            header.gameObject.AddComponent<HudView>();

            RectTransform currency = NewRect("ui_panel_header_currency", header);
            Place(currency, TopRight, TopRight, TopRight, new Vector2(-28f, -24f), new Vector2(280f, 84f));
            AddImage(currency, LoadSprite("ui_card_frame_4px_zone.png"), Image.Type.Sliced, new Color(0f, 0f, 0f, 0.4f));

            RectTransform goldIcon = NewRect(UiNames.ImageHeaderGoldIcon, currency);
            Place(goldIcon, MiddleLeft, MiddleLeft, new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(92f, 52f));
            AddImage(goldIcon, LoadSprite("UI_icon_gold.png"), Image.Type.Simple);

            RectTransform goldText = NewRect(UiNames.TextHeaderGold, currency);
            Place(goldText, MiddleLeft, MiddleLeft, new Vector2(0f, 0.5f), new Vector2(118f, 0f), new Vector2(150f, 60f));
            AddText(goldText, "0", 42f, GoldText, TextAlignmentOptions.MidlineLeft);
        }

        // -------------------------------------------------------- Zones strip

        private static ZoneProgressView CreateZonesPanel(RectTransform parent)
        {
            RectTransform panel = NewRect(UiNames.PanelZones, parent);
            Place(panel, TopCenter, TopCenter, TopCenter, new Vector2(0f, -140f), new Vector2(1000f, 140f));
            var view = panel.gameObject.AddComponent<ZoneProgressView>();

            RectTransform frame = NewRect(UiNames.ImageZonesFrame, panel);
            StretchFull(frame);
            AddImage(frame, LoadSprite("ui_card_zone_map_frame.png"), Image.Type.Sliced);

            RectTransform viewport = NewRect(UiNames.PanelZonesViewport, panel);
            StretchFull(viewport, 16f);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = NewRect(UiNames.TransformZonesContent, viewport);
            Place(content, Center, Center, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(10f, 116f));

            return view;
        }

        // ---------------------------------------------------- Collected panel

        private static RewardsPanelView CreateCollectedPanel(RectTransform parent)
        {
            RectTransform panel = NewRect(UiNames.PanelCollected, parent);
            Place(panel, TopCenter, TopCenter, TopCenter, new Vector2(0f, -292f), new Vector2(1040f, 250f));
            var view = panel.gameObject.AddComponent<RewardsPanelView>();

            RectTransform frame = NewRect(UiNames.ImageCollectedFrame, panel);
            StretchFull(frame);
            AddImage(frame, LoadSprite("ui_card_frame_gardient.png"), Image.Type.Sliced, PanelTint);

            RectTransform title = NewRect(UiNames.TextCollectedTitle, panel);
            Place(title, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(26f, -12f), new Vector2(320f, 36f));
            AddText(title, "COLLECTED", 26f, GreyText, TextAlignmentOptions.MidlineLeft);

            RectTransform content = NewRect(UiNames.TransformCollectedContent, panel);
            StretchWithOffsets(content, 20f, 20f, 54f, 14f);
            content.gameObject.AddComponent<RectMask2D>();
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            // 5 x 192 + 4 x 6 = 984 <= 1000 content width; 3 x 56 + 2 x 7 = 182 = content height.
            grid.cellSize = new Vector2(192f, 56f);
            grid.spacing = new Vector2(6f, 7f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.childAlignment = TextAnchor.UpperLeft;

            return view;
        }

        // -------------------------------------------------------- Wheel panel

        private static WheelView CreateWheelPanel(RectTransform parent)
        {
            RectTransform panel = NewRect(UiNames.PanelWheel, parent);
            Place(panel, Center, Center, Center, new Vector2(0f, -190f), new Vector2(940f, 1100f));
            var view = panel.gameObject.AddComponent<WheelView>();

            RectTransform title = NewRect(UiNames.TextWheelTitle, panel);
            Place(title, TopCenter, TopCenter, TopCenter, Vector2.zero, new Vector2(760f, 76f));
            AddText(title, "BRONZE SPIN", 60f, GoldText, TextAlignmentOptions.Center);

            RectTransform pivot = NewRect(UiNames.TransformWheelPivot, panel);
            Place(pivot, Center, Center, Center, new Vector2(0f, -70f), new Vector2(900f, 900f));

            RectTransform rotator = NewRect(UiNames.TransformWheelRotator, pivot);
            StretchFull(rotator);

            RectTransform baseImage = NewRect(UiNames.ImageWheelBase, rotator);
            StretchFull(baseImage);
            // Square sprite in a square rect scaled uniformly — no distortion.
            AddImage(baseImage, LoadSprite("ui_spin_bronze_base.png"), Image.Type.Simple);

            RectTransform slices = NewRect(UiNames.TransformWheelSlices, rotator);
            StretchFull(slices);

            RectTransform indicator = NewRect(UiNames.ImageWheelIndicator, pivot);
            Place(indicator, Center, Center, Center, new Vector2(0f, 428f), new Vector2(76f, 104f));
            AddImage(indicator, LoadSprite("ui_spin_bronze_indicator.png"), Image.Type.Simple);

            RectTransform spinButton = NewRect(UiNames.ButtonWheelSpin, pivot);
            Place(spinButton, Center, Center, Center, Vector2.zero, new Vector2(240f, 240f));
            Image spinImage = AddImage(spinButton, LoadSprite("ui_spin_generic_button.png"), Image.Type.Simple, raycastTarget: true);
            AddButton(spinImage);

            return view;
        }

        // ------------------------------------------------------------ Actions

        private static ActionsView CreateActionsPanel(RectTransform parent)
        {
            RectTransform panel = NewRect(UiNames.PanelActions, parent);
            Place(panel, BottomCenter, BottomCenter, BottomCenter, new Vector2(0f, 36f), new Vector2(720f, 140f));
            var view = panel.gameObject.AddComponent<ActionsView>();

            RectTransform leaveButton = NewRect(UiNames.ButtonActionsLeave, panel);
            Place(leaveButton, Center, Center, Center, Vector2.zero, new Vector2(560f, 118f));
            Image leaveImage = AddImage(leaveButton, LoadSprite("UI_button_orange_standard.png"), Image.Type.Sliced, raycastTarget: true);
            AddButton(leaveImage);

            RectTransform label = NewRect(UiNames.TextActionsLeaveLabel, leaveButton);
            StretchFull(label);
            AddText(label, "COLLECT & LEAVE", 38f, Color.white, TextAlignmentOptions.Center);

            return view;
        }

        // ------------------------------------------------------------- Popups

        private static BombPopupView CreateBombPopup(RectTransform parent)
        {
            RectTransform popup = CreatePopupShell(parent, UiNames.PopupBomb, new Vector2(880f, 1020f),
                new Color(0.14f, 0.06f, 0.07f, 0.97f), out RectTransform content);
            var view = popup.gameObject.AddComponent<BombPopupView>();

            RectTransform title = NewRect(UiNames.TextPopupBombTitle, content);
            Place(title, TopCenter, TopCenter, TopCenter, new Vector2(0f, -40f), new Vector2(780f, 130f));
            AddText(title, "OH NO, A BOMB EXPLODED\nRIGHT IN YOUR HANDS!", 44f, new Color(1f, 0.36f, 0.3f),
                TextAlignmentOptions.Center);

            RectTransform message = NewRect(UiNames.TextPopupBombMessage, content);
            Place(message, TopCenter, TopCenter, TopCenter, new Vector2(0f, -186f), new Vector2(720f, 50f));
            AddText(message, "Revive to keep your rewards and continue.", 30f, GreyText, TextAlignmentOptions.Center);

            RectTransform vfx = NewRect(UiNames.TransformPopupBombVfx, content);
            Place(vfx, Center, Center, Center, new Vector2(0f, -80f), new Vector2(540f, 540f));
            AddImage(vfx, LoadSprite("ui_vfx_offer_shine.tga"), Image.Type.Simple, new Color(1f, 0.32f, 0.28f, 0.5f));

            RectTransform bombIcon = NewRect(UiNames.ImagePopupBombIcon, content);
            Place(bombIcon, Center, Center, Center, new Vector2(0f, -80f), new Vector2(350f, 350f));
            AddImage(bombIcon, LoadSprite("ui_card_icon_death.png"), Image.Type.Simple);

            RectTransform giveUp = NewRect(UiNames.ButtonPopupBombGiveUp, content);
            Place(giveUp, BottomCenter, BottomCenter, BottomCenter, new Vector2(-190f, 60f), new Vector2(330f, 110f));
            Image giveUpImage = AddImage(giveUp, LoadSprite("UI_button_grey_standard.png"), Image.Type.Sliced, raycastTarget: true);
            AddButton(giveUpImage);

            RectTransform giveUpLabel = NewRect(UiNames.TextPopupBombGiveUpLabel, giveUp);
            StretchFull(giveUpLabel);
            AddText(giveUpLabel, "GIVE UP", 34f, new Color(0.88f, 0.9f, 0.93f), TextAlignmentOptions.Center);

            RectTransform revive = NewRect(UiNames.ButtonPopupBombRevive, content);
            Place(revive, BottomCenter, BottomCenter, BottomCenter, new Vector2(190f, 60f), new Vector2(330f, 110f));
            Image reviveImage = AddImage(revive, LoadSprite("UI_button_orange_standard.png"), Image.Type.Sliced, raycastTarget: true);
            AddButton(reviveImage);

            RectTransform reviveLabel = NewRect(UiNames.TextPopupBombReviveLabel, revive);
            Place(reviveLabel, TopCenter, TopCenter, TopCenter, new Vector2(0f, -12f), new Vector2(300f, 40f));
            AddText(reviveLabel, "REVIVE", 30f, Color.white, TextAlignmentOptions.Center);

            RectTransform reviveGold = NewRect(UiNames.ImagePopupBombReviveGold, revive);
            Place(reviveGold, Center, Center, Center, new Vector2(-46f, -24f), new Vector2(62f, 36f));
            AddImage(reviveGold, LoadSprite("UI_icon_gold.png"), Image.Type.Simple);

            RectTransform reviveCost = NewRect(UiNames.TextPopupBombReviveCost, revive);
            Place(reviveCost, Center, Center, new Vector2(0f, 0.5f), new Vector2(-6f, -24f), new Vector2(120f, 40f));
            AddText(reviveCost, "25", 32f, Color.white, TextAlignmentOptions.MidlineLeft);

            return view;
        }

        private static CashOutPopupView CreateCashOutPopup(RectTransform parent)
        {
            RectTransform popup = CreatePopupShell(parent, UiNames.PopupCashOut, new Vector2(880f, 1150f),
                new Color(0.08f, 0.10f, 0.15f, 0.97f), out RectTransform content);
            var view = popup.gameObject.AddComponent<CashOutPopupView>();

            RectTransform title = NewRect(UiNames.TextPopupCashOutTitle, content);
            Place(title, TopCenter, TopCenter, TopCenter, new Vector2(0f, -44f), new Vector2(760f, 70f));
            AddText(title, "REWARDS COLLECTED", 46f, GoldText, TextAlignmentOptions.Center);

            RectTransform rewards = NewRect(UiNames.TransformPopupCashOutRewards, content);
            Place(rewards, TopCenter, TopCenter, TopCenter, new Vector2(0f, -150f), new Vector2(800f, 740f));
            // Mask keeps overflow rows inside the popup and legitimizes the rows' maskable flag.
            rewards.gameObject.AddComponent<RectMask2D>();
            var grid = rewards.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(250f, 86f);
            grid.spacing = new Vector2(12f, 12f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.UpperCenter;

            RectTransform collect = NewRect(UiNames.ButtonPopupCashOutCollect, content);
            Place(collect, BottomCenter, BottomCenter, BottomCenter, new Vector2(0f, 60f), new Vector2(480f, 120f));
            Image collectImage = AddImage(collect, LoadSprite("UI_button_orange_standard.png"), Image.Type.Sliced, raycastTarget: true);
            AddButton(collectImage);

            RectTransform label = NewRect(UiNames.TextPopupCashOutCollectLabel, collect);
            StretchFull(label);
            AddText(label, "COLLECT", 40f, Color.white, TextAlignmentOptions.Center);

            return view;
        }

        private static RectTransform CreatePopupShell(
            RectTransform parent, string name, Vector2 contentSize, Color frameTint, out RectTransform content)
        {
            RectTransform popup = NewRect(name, parent);
            StretchFull(popup);
            popup.gameObject.AddComponent<CanvasGroup>();

            RectTransform overlay = NewRect(UiNames.ImagePopupOverlay, popup);
            StretchFull(overlay);
            // The single intentional full-screen raycast blocker per popup.
            AddImage(overlay, null, Image.Type.Simple, new Color(0f, 0f, 0f, 0.72f), raycastTarget: true);

            content = NewRect(UiNames.TransformPopupContent, popup);
            Place(content, Center, Center, Center, Vector2.zero, contentSize);

            RectTransform frame = NewRect(UiNames.ImagePopupFrame, content);
            StretchFull(frame);
            AddImage(frame, LoadSprite("ui_card_frame_gardient.png"), Image.Type.Sliced, frameTint);

            return popup;
        }

        // ----------------------------------------------------------- FX layer

        private static void CreateFxLayer(RectTransform parent)
        {
            RectTransform fx = NewRect(UiNames.TransformFx, parent);
            StretchFull(fx);
            fx.gameObject.AddComponent<RewardFlyer>();
        }

        // ------------------------------------------------------------ Helpers

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);

        private static RectTransform NewRect(string name, Transform parent)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.layer = LayerMask.NameToLayer("UI");
            var rect = (RectTransform)gameObject.transform;
            if (parent != null)
                rect.SetParent(parent, false);
            return rect;
        }

        private static void Place(
            RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        private static void StretchFull(RectTransform rect, float margin = 0f) =>
            StretchWithOffsets(rect, margin, margin, margin, margin);

        private static void StretchWithOffsets(RectTransform rect, float left, float right, float top, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = Center;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static Image AddImage(
            RectTransform rect, Sprite sprite, Image.Type type, Color? color = null,
            bool raycastTarget = false, bool maskable = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = type;
            image.color = color ?? Color.white;
            image.raycastTarget = raycastTarget;
            image.maskable = maskable;
            if (type == Image.Type.Simple)
                image.preserveAspect = true; // never stretch source art (also for sprites assigned at runtime)
            return image;
        }

        private static TextMeshProUGUI AddText(
            RectTransform rect, string text, float fontSize, Color color, TextAlignmentOptions alignment,
            bool maskable = false)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.fontStyle = FontStyles.Bold;
            label.enableWordWrapping = false;
            label.raycastTarget = false;
            label.maskable = maskable;
            return label;
        }

        private static Button AddButton(Image targetImage)
        {
            var button = targetImage.gameObject.AddComponent<Button>();
            button.targetGraphic = targetImage;
            return button;
        }

        private static Sprite LoadSprite(string fileName)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(WheelGamePaths.Art(fileName));
            if (sprite == null)
                Debug.LogError($"[WheelGame] Missing sprite '{fileName}'. Run 'Tools/Wheel Game/1. Reimport Art' first.");
            return sprite;
        }

        private static void AssignReference(Component target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"[WheelGame] Field '{fieldName}' not found on {target.GetType().Name}.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
