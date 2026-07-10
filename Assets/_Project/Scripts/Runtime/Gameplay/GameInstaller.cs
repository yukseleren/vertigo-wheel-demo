using UnityEngine;
using WheelGame.Core;
using WheelGame.Core.Data;
using WheelGame.Gameplay.States;
using WheelGame.UI;
using WheelGame.UI.Views;

namespace WheelGame.Gameplay
{
    /// <summary>
    /// Composition root: the only place that news up services, wires observers and
    /// registers states. Everything below it depends on interfaces, so pieces can
    /// be swapped (e.g. a scripted IRandomProvider for QA) in exactly one line.
    /// View references resolve automatically by name via [AutoBind] in OnValidate.
    /// </summary>
    public sealed class GameInstaller : AutoBoundBehaviour
    {
        [Header("Data (assigned by the scene generator)")]
        [SerializeField] private GameConfig _config;

        [Header("Views (auto-bound by name, scene-wide)")]
        [AutoBind(UiNames.PanelWheel, AutoBindScope.Scene)]
        [SerializeField] private WheelView _wheelView;

        [AutoBind(UiNames.PanelZones, AutoBindScope.Scene)]
        [SerializeField] private ZoneProgressView _zonesView;

        [AutoBind(UiNames.PanelCollected, AutoBindScope.Scene)]
        [SerializeField] private RewardsPanelView _rewardsView;

        [AutoBind(UiNames.PanelHeader, AutoBindScope.Scene)]
        [SerializeField] private HudView _hudView;

        [AutoBind(UiNames.PanelActions, AutoBindScope.Scene)]
        [SerializeField] private ActionsView _actionsView;

        [AutoBind(UiNames.PopupBomb, AutoBindScope.Scene)]
        [SerializeField] private BombPopupView _bombPopupView;

        [AutoBind(UiNames.PopupCashOut, AutoBindScope.Scene)]
        [SerializeField] private CashOutPopupView _cashOutPopupView;

        [AutoBind(UiNames.TransformFx, AutoBindScope.Scene)]
        [SerializeField] private RewardFlyer _rewardFlyer;

        private GameStateMachine _stateMachine;
        private ISaveService _saveService;
        private CurrencyWallet _wallet;
        private RewardInventory _inventory;

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError(
                    "[WheelGame] GameInstaller has no GameConfig assigned. Run 'Tools/Wheel Game/0. Generate Everything'.",
                    this);
                enabled = false;
                return;
            }

            Application.targetFrameRate = 60;

            _saveService = new PlayerPrefsSaveService();
            _inventory = new RewardInventory();
            var session = new GameSession(_inventory);
            _wallet = new CurrencyWallet(_saveService.LoadGold(_config.StartingGold));

            IRandomProvider random = new SystemRandomProvider();
            IZoneRules rules = new ZoneRules(_config.SafeZoneInterval, _config.SuperZoneInterval);

            var views = new GameViews(
                _wheelView, _zonesView, _rewardsView, _hudView,
                _actionsView, _bombPopupView, _cashOutPopupView, _rewardFlyer);

            var context = new GameContext(
                _config, session, _wallet, rules, random,
                new WeightedSpinResultSelector(random),
                new WheelContentResolver(),
                views);

            _stateMachine = new GameStateMachine();
            _stateMachine.Register(new SetupZoneState(context, _stateMachine));
            _stateMachine.Register(new IdleState(context, _stateMachine));
            _stateMachine.Register(new SpinState(context, _stateMachine));
            _stateMachine.Register(new RewardState(context, _stateMachine));
            _stateMachine.Register(new BombState(context, _stateMachine));
            _stateMachine.Register(new CashOutState(context, _stateMachine));

            // Observer wiring: model events push into passive views.
            _wallet.Changed += OnGoldChanged;
            _inventory.Changed += OnInventoryChanged;
            _stateMachine.StateChanged += OnStateChanged;
        }

        private void Start()
        {
            _hudView.SetGold(_wallet.Gold, false);
            _rewardsView.Render(_inventory.Snapshot());
            _stateMachine.ChangeState<SetupZoneState>();
        }

        private void OnDestroy()
        {
            if (_wallet != null)
                _wallet.Changed -= OnGoldChanged;
            if (_inventory != null)
                _inventory.Changed -= OnInventoryChanged;
            if (_stateMachine != null)
                _stateMachine.StateChanged -= OnStateChanged;
        }

        private void OnGoldChanged(long gold)
        {
            _saveService.SaveGold(gold);
            _hudView.SetGold(gold, true);
        }

        private void OnInventoryChanged() => _rewardsView.Render(_inventory.Snapshot());

        private static void OnStateChanged(IGameState state) =>
            Debug.Log($"[WheelGame] State -> {state.GetType().Name}");
    }
}
