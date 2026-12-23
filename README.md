# Jackpot Arcade — Unity Slot Game Assignment

A three-reel, center-payline arcade slot machine using the supplied cabinet and symbol art. The game uses virtual credits only; no purchases, deposits or real-money rewards.

## Run in Unity
1. Install Unity 2022.3.62f1 (2022.3 LTS) and the WebGL Build Support module through Unity Hub.
2. In Unity Hub, select Add > Add project from disk and select this repository root (the folder containing Assets, Packages and ProjectSettings).
3. Wait for the first asset import, open `Assets/Scenes/SlotMachine.unity`, select the Game view at 16:9 and press Play. The canvas and reels are constructed at runtime; no Inspector wiring is required.
4. Choose a bet (10, 50 or 100 virtual credits) and click SPIN. The reels stop one by one. Reset credits starts a fresh session.
5. In the editor menu, choose Jackpot > Run rule checks. Inspect the Console for the results. Use the manual checklist below to verify UI and animation.

## Build and run WebGL
Use Jackpot > Build WebGL to build the included scene to `Build/WebGL/` with compression disabled for simple static hosting. Alternatively, use File > Build Settings > WebGL > Switch Platform > Build and Run, select `Build/WebGL` as the output directory. If using a local server, from the repository root run:

```sh
python -m http.server 8000 --directory Build/WebGL
```

Open http://localhost:8000/ in a desktop browser. Do not open `index.html` directly from the filesystem. The generated Unity build must contain `index.html` and its runtime files in `Build/`. **This source package does not include a compiled WebGL build; generate and test it before submission.**

## Winning logic and payout
A spin draws each of the three reel outcomes independently using Unity's integer `Random.Range(0, 4)`. Only three identical center-line symbols win. A mismatch pays zero. The bet is deducted once and the gross payout is credited after all three reels stop.

| Matching symbol | Gross payout multiplier | Example at 10 credits |
|---|---:|---:|
| Seven | 25× | 250 |
| BAR | 20× | 200 |
| Bell | 12× | 120 |
| Cherry | 7× | 70 |

There are 64 equally likely outcomes under the uniform independent model; four win, so the theoretical hit rate is 6.25%. The illustrative payout table totals 64 multiplier units across those outcomes, so its theoretical expected gross payout equals the stake (100%). Short sessions vary. Unity's PRNG is suitable for a local demo, not certified or cryptographically secure wagering systems.

## Approach and architecture
- `SlotRules` defines symbols, the paytable and pure win evaluation.
- `SlotSession` owns balance, bet, pending outcomes and the spin lock. `ISymbolRandom` enables deterministic rule checks.
- `ReelView` scrolls five reused symbol cells behind a rectangular mask. Smoothstep position interpolation produces acceleration and deceleration, staggered stops and exact final alignment. The presentation cannot change outcomes.
- `SlotMachineController` composes the supplied artwork and Unity UI, handles inputs and coordinates animation and settlement. Inputs are disabled during a spin.
- `SlotGameTools` provides an editor rule-check menu and a repeatable WebGL build command.

Optional features: selectable bet, visible paytable, virtual credit reset, lever animation and highlighted payline on a win.

## Structure
```
Assets/
  Scripts/       Game rules, state, controller and animation
  Scenes/        Main scene
  UI/Resources/  Original artwork loaded at runtime
  Editor/        Rule checks and WebGL build utility
  Prefabs/       Reserved; current UI is constructed in code
  Animations/    Reserved; current animation is coroutine-driven
  Sounds/        Reserved; no audio supplied or added
Build/WebGL/     Actual build destination (not generated yet)
Docs/            Supplied GIF design reference
```

## Verification checklist
- Open scene in editor and press Play; inspect Console for errors.
- Verify cabinet, symbols, balance, bet controls and payout display at 16:9 and a different aspect ratio.
- Spin repeatedly; confirm smooth motion and staggered stops, then verify the center symbols match the result.
- Check bet deduction and payout; check mismatches pay zero.
- Try rapidly clicking SPIN, changing bets or resetting while spinning; there should be no duplicate settlement.
- Verify low-balance behavior and reset credits.
- Run Jackpot > Run rule checks (exhaustive 64 outcomes, spin lock, payout and reset).
- Generate WebGL, run from HTTP, repeat the checks in a browser.

## Submission
The included local Git history records the actual source assembly stages. Continue with your own commits for Unity import fixes, play testing, UI improvements and the generated WebGL build. Before publishing publicly, confirm the assignment assets may be redistributed. Do not claim an Editor test or WebGL build has been completed until you have performed it. The source was generated with assistance and has not been compiled or run in Unity in the generation environment. No public repository has been created.
