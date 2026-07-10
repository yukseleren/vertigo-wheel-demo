# Wheel Of Fortune — Vertigo Games Developer Demo

A Critical Strike-style "wheel of fortune" gamble loop built with Unity 2021.3 LTS.
Spin the revolver-cylinder wheel each zone; every reward is at risk until you cash
out at a safe zone. Hitting the bomb loses the run — or revive with gold.

## Screenshots

| 20:9 | 16:9 | 4:3 |
|:---:|:---:|:---:|
| ![20:9](docs/screenshot_20-9.png) | ![16:9](docs/screenshot_16-9.png) | ![4:3](docs/screenshot_4-3.png) |

🎬 **Gameplay video:** [_link in the release notes_](https://youtube.com/shorts/Sl1SOprQkLk?si=QK2ih8JFQ_g9d8cz)

## Game rules

- Every zone presents an 8-slice wheel; one spin per zone.
- **Normal zones** use the bronze wheel and contain one **bomb** slice.
- Every **5th zone** is a **safe zone**: risk-free silver wheel, no bomb.
- Every **30th zone** is a **super zone**: golden wheel with special rewards, no bomb.
- Rewards scale up every zone (`amount = base + perZone × (zone − 1)`).
- The player may **collect & leave** only while the wheel is idle in a safe/super zone.
- Bomb → lose all collected rewards, restart from zone 1 — or **revive for 25 gold**
  (bonus continue system) and carry on from the next zone.

## Opening the project

1. Install **Unity 2021.3 LTS** (any 2021.3.x) with *Android Build Support
   (+ SDK & NDK Tools, OpenJDK)*.
2. Open the project folder. Unity packages restore automatically; DOTween
   (Demigiant, Asset Store) is included in the repo under `Assets/Plugins/Demigiant/`.
3. The generated scene ships in the repo: open `Assets/_Project/Scenes/scene_game.unity`
   and press Play.

Everything in the project can also be rebuilt from code:
`Tools ▸ Wheel Game ▸ 0. Generate Everything` re-imports art (sprite settings +
9-slice borders), regenerates the ScriptableObjects, the sprite atlas, the whole
scene and the player settings.

## Architecture

```
Assets/_Project/Scripts
├── Core/          Engine-light game logic (own asmdef, unit-tested)
│   ├── GameStateMachine, IGameState        State pattern for the game flow
│   ├── ZoneRules                           zone → Normal/Safe/Super classification
│   ├── WeightedSpinResultSelector          roulette-wheel selection (Strategy)
│   ├── RewardInventory / CurrencyWallet    at-risk loot vs. persistent gold
│   ├── WheelContentResolver                zone-scaled slice amounts
│   └── Data/                               ScriptableObjects: RewardDefinition,
│                                           WheelConfig (editable slices), GameConfig
├── Runtime/
│   ├── Gameplay/                           Composition root + the six states
│   │   GameInstaller (only `new` site)     Setup → Idle → Spin → Reward/Bomb/CashOut
│   └── UI/                                 Passive views (humble object)
│       AutoBind + AutoBinder               OnValidate reference binding by name
├── Editor/                                 Generators: art import, data, atlas,
│                                           scene, player settings, APK build,
│                                           UI-hygiene audit, screenshots
└── Tests/EditMode/                         NUnit tests for all core logic
```

Key decisions:

- **Outcome first, animation second.** `SpinState` picks the winning slice with a
  weighted random *before* the wheel animates toward it (DOTween). Views are
  deterministic and dumb; all chance sits behind `IRandomProvider`, so tests are
  reproducible.
- **State pattern** drives the loop; each state subscribes to view events on
  `Enter` and unsubscribes on `Exit` — no flags, no update polling.
- **Data-driven wheels.** Slice content, weights, growth rates, zone cadence and
  the revive price are all ScriptableObjects editable in the Inspector.
- **Composition root.** `GameInstaller` is the only place that constructs
  services; states depend on interfaces (`IZoneRules`, `ISpinResultSelector`, …).
- **Pooling** for zone chips, reward rows and wheel slices — zero steady-state
  allocation while playing.

## Designer configuration — change the game without code

All tuning lives in ScriptableObject assets under `Assets/_Project/Data/`:

| Asset | What you can change |
|---|---|
| `game_config` | Safe/super zone cadence (default every 5th / 30th), starting gold, revive cost, which reward banks into the wallet, spin feel (duration, full rotations, landing jitter) |
| `Wheels/wheel_bronze`, `wheel_silver`, `wheel_golden` | Title text & color, base/indicator sprites, and the **slice table** — per slice: reward, base amount, per-zone growth, landing weight |
| `Rewards/reward_*` | One asset per reward type: display name, icon sprite, bomb flag |

Common edits:

- **Swap a slice's content:** select a wheel asset → *Content (editable per slice)* →
  drag any `reward_*` asset into a slice's *Reward* field.
- **Change the odds:** a slice's *Weight* is its relative landing probability
  (all 1 = uniform). Weight `0` means the slice can never win; raising the bomb's
  weight is a quick way to test the bomb flow.
- **Reward growth per zone:** resolved amount = `Base Amount + Amount Per Zone × (zone − 1)`.
- **New reward type:** right-click → *Create → Wheel Game → Reward Definition*,
  pick an icon, drag it into any wheel — no code changes needed.

Validation runs as you type (`WheelConfig.OnValidate`): the Console warns about a
missing bomb on a normal wheel, a bomb on a risk-free wheel, a slice count other
than 8 (the cylinder art has 8 chambers), empty reward references and always-zero
amounts.

Note: `Tools ▸ Wheel Game ▸ 2. Generate Data Assets` rebuilds these assets with the
default balancing — run it to reset, avoid it after hand-tuning.

## UI compliance checklist

| Rule | Where |
|------|-------|
| Canvas Scaler mode Expand | `SceneGenerator.CreateCanvasWithSafeArea` |
| TextMeshPro everywhere | all labels are `TextMeshProUGUI` |
| `_value` suffix on changing elements | `UiNames` constants |
| root-general → specific naming | `UiNames` (e.g. `ui_image_wheel_base_value`) |
| No stray RaycastTarget / Maskable | generator defaults both off; `Tools ▸ Wheel Game ▸ 7. Audit UI Hygiene` verifies |
| Animation on separated transforms | tweens target `ui_transform_*` children only |
| Anchors/pivots per aspect | header/zones top, wheel center, actions bottom; safe-area fitter |
| Button refs from OnValidate | `[AutoBind]` + `AutoBinder` in `AutoBoundBehaviour.OnValidate` |
| Sliced sprites | 9-slice borders set at import (`ArtImportConfigurator`), buttons/frames use `Image.Type.Sliced` |
| No Inspector OnClick | listeners added in `Awake` in code only |
| No stretched images | `preserveAspect` enforced for all Simple images |

Supported aspects: 20:9, 16:9, 4:3 (portrait). The Expand scaler plus
top/center/bottom anchoring keeps every panel visible and undistorted.

## Tests

`Window ▸ General ▸ Test Runner ▸ EditMode ▸ Run All` — covers zone rules
(incl. zone 30 = Super precedence), weighted selection edge cases, inventory
accumulation/clearing, wallet spending, state transitions, zone scaling and
amount formatting.

## Building the APK

`Tools ▸ Wheel Game ▸ 6. Build Android APK` → `Builds/WheelOfFortune.apk`
(IL2CPP, ARMv7 + ARM64, portrait, min API 22).

## Credits

UI art assets provided by Vertigo Games for this assignment. DOTween by Demigiant.
