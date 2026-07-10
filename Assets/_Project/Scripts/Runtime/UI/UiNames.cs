namespace WheelGame.UI
{
    /// <summary>
    /// Single source of truth for UI GameObject names. The scene generator creates
    /// objects with these names and <see cref="AutoBinder"/> resolves references by
    /// them, so a rename can never silently break a binding.
    /// Convention: ui_[type]_[section]_[element], "_value" suffix on elements whose
    /// content changes at runtime.
    /// </summary>
    public static class UiNames
    {
        // Roots
        public const string RootCanvas = "ui_root_canvas";
        public const string PanelSafeArea = "ui_panel_safearea";
        public const string ImageBackground = "ui_image_background";
        public const string TransformFx = "ui_transform_fx";
        public const string ImageFxReward = "ui_image_fx_reward";
        public const string GameInstaller = "game_installer";

        // Header / HUD
        public const string PanelHeader = "ui_panel_header";
        public const string ImageHeaderGoldIcon = "ui_image_header_gold_icon";
        public const string TextHeaderGold = "ui_text_header_gold_value";

        // Zone progress strip
        public const string PanelZones = "ui_panel_zones";
        public const string ImageZonesFrame = "ui_image_zones_frame";
        public const string PanelZonesViewport = "ui_panel_zones_viewport";
        public const string TransformZonesContent = "ui_transform_zones_content";
        public const string ItemZone = "ui_item_zone";
        public const string ImageZoneChip = "ui_image_zone_chip_value";
        public const string TextZoneNumber = "ui_text_zone_number_value";

        // Collected rewards panel
        public const string PanelCollected = "ui_panel_collected";
        public const string ImageCollectedFrame = "ui_image_collected_frame";
        public const string TextCollectedTitle = "ui_text_collected_title";
        public const string TransformCollectedContent = "ui_transform_collected_content";
        public const string ItemReward = "ui_item_reward";
        public const string ImageRewardIcon = "ui_image_reward_icon_value";
        public const string TextRewardAmount = "ui_text_reward_amount_value";

        // Wheel
        public const string PanelWheel = "ui_panel_wheel";
        public const string TextWheelTitle = "ui_text_wheel_title_value";
        public const string TransformWheelPivot = "ui_transform_wheel_pivot";
        public const string TransformWheelRotator = "ui_transform_wheel_rotator";
        public const string ImageWheelBase = "ui_image_wheel_base_value";
        public const string TransformWheelSlices = "ui_transform_wheel_slices";
        public const string ItemWheelSlice = "ui_item_wheel_slice";
        public const string ImageWheelSliceIcon = "ui_image_wheel_slice_icon_value";
        public const string TextWheelSliceAmount = "ui_text_wheel_slice_amount_value";
        public const string ImageWheelIndicator = "ui_image_wheel_indicator_value";
        public const string ButtonWheelSpin = "ui_button_wheel_spin";

        // Bottom actions
        public const string PanelActions = "ui_panel_actions";
        public const string ButtonActionsLeave = "ui_button_actions_leave";
        public const string TextActionsLeaveLabel = "ui_text_actions_leave_label";

        // Shared popup children (unique within each popup branch)
        public const string ImagePopupOverlay = "ui_image_popup_overlay";
        public const string TransformPopupContent = "ui_transform_popup_content";
        public const string ImagePopupFrame = "ui_image_popup_frame";

        // Bomb popup
        public const string PopupBomb = "ui_popup_bomb";
        public const string TextPopupBombTitle = "ui_text_popup_bomb_title";
        public const string TextPopupBombMessage = "ui_text_popup_bomb_message";
        public const string TransformPopupBombVfx = "ui_transform_popup_bomb_vfx";
        public const string ImagePopupBombIcon = "ui_image_popup_bomb_icon";
        public const string ButtonPopupBombGiveUp = "ui_button_popup_bomb_giveup";
        public const string TextPopupBombGiveUpLabel = "ui_text_popup_bomb_giveup_label";
        public const string ButtonPopupBombRevive = "ui_button_popup_bomb_revive";
        public const string TextPopupBombReviveLabel = "ui_text_popup_bomb_revive_label";
        public const string ImagePopupBombReviveGold = "ui_image_popup_bomb_revive_gold";
        public const string TextPopupBombReviveCost = "ui_text_popup_bomb_revive_cost_value";

        // Cash-out popup
        public const string PopupCashOut = "ui_popup_cashout";
        public const string TextPopupCashOutTitle = "ui_text_popup_cashout_title";
        public const string TransformPopupCashOutRewards = "ui_transform_popup_cashout_rewards";
        public const string ButtonPopupCashOutCollect = "ui_button_popup_cashout_collect";
        public const string TextPopupCashOutCollectLabel = "ui_text_popup_cashout_collect_label";
    }
}
