using System;
using System.Collections.Generic;
using WheelGame.Core;
using WheelGame.Core.Data;
using WheelGame.UI.Views;

namespace WheelGame.Gameplay
{
    /// <summary>All scene views the game flow drives, grouped for injection.</summary>
    public sealed class GameViews
    {
        public WheelView Wheel { get; }
        public ZoneProgressView Zones { get; }
        public RewardsPanelView Rewards { get; }
        public HudView Hud { get; }
        public ActionsView Actions { get; }
        public BombPopupView BombPopup { get; }
        public CashOutPopupView CashOutPopup { get; }
        public RewardFlyer Flyer { get; }

        public GameViews(
            WheelView wheel,
            ZoneProgressView zones,
            RewardsPanelView rewards,
            HudView hud,
            ActionsView actions,
            BombPopupView bombPopup,
            CashOutPopupView cashOutPopup,
            RewardFlyer flyer)
        {
            Wheel = wheel;
            Zones = zones;
            Rewards = rewards;
            Hud = hud;
            Actions = actions;
            BombPopup = bombPopup;
            CashOutPopup = cashOutPopup;
            Flyer = flyer;
        }
    }

    /// <summary>The wheel currently on screen, resolved for the active zone.</summary>
    public sealed class WheelSnapshot
    {
        public WheelConfig Config { get; }
        public ZoneKind Kind { get; }
        public IReadOnlyList<ResolvedSlice> Slices { get; }

        public WheelSnapshot(WheelConfig config, ZoneKind kind, IReadOnlyList<ResolvedSlice> slices)
        {
            Config = config;
            Kind = kind;
            Slices = slices;
        }
    }

    /// <summary>
    /// Shared dependencies handed to every state by the composition root
    /// (constructor injection without a DI framework).
    /// </summary>
    public sealed class GameContext
    {
        public GameConfig Config { get; }
        public GameSession Session { get; }
        public CurrencyWallet Wallet { get; }
        public IZoneRules Rules { get; }
        public IRandomProvider Random { get; }
        public ISpinResultSelector Selector { get; }
        public IWheelContentResolver Resolver { get; }
        public GameViews Views { get; }

        /// <summary>Set by SetupZoneState each zone.</summary>
        public WheelSnapshot CurrentWheel { get; set; }

        /// <summary>Winning slice index of the latest spin, set by SpinState.</summary>
        public int LastResultIndex { get; set; } = -1;

        public GameContext(
            GameConfig config,
            GameSession session,
            CurrencyWallet wallet,
            IZoneRules rules,
            IRandomProvider random,
            ISpinResultSelector selector,
            IWheelContentResolver resolver,
            GameViews views)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Session = session ?? throw new ArgumentNullException(nameof(session));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Random = random ?? throw new ArgumentNullException(nameof(random));
            Selector = selector ?? throw new ArgumentNullException(nameof(selector));
            Resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            Views = views ?? throw new ArgumentNullException(nameof(views));
        }
    }
}
