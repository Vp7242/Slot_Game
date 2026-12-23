# Slot Game

## Overview
A 3-reel, single-payline slot machine built in Unity 6 (Universal 2D). Match all three symbols on the center payline to win, with selectable bet sizes of 10, 50, or 100 credits.

## Play Online (WebGL)
**Live Build:** https://vp7242.github.io/Slot_Game/

### Run Locally
To test the WebGL build locally, run `python -m http.server` inside the `docs` folder and open `http://localhost:8000` in your browser.

## Controls
- **Click the Lever** or press **Space** to spin.
- **Left / Right Arrows** to decrease or increase the bet.

## Payouts (3 of a Kind)
| Symbol | Multiplier |
| :--- | :--- |
| 7 7 7 | 100x |
| BAR BAR BAR | 30x |
| Bell x3 | 12x |
| Cherry x3 | 4x |

## Features
- Interactive lever with pulled-down state and input locking during spins
- Three bet tiers (10, 50, 100) with automatic bet step-down when credits run low
- Weighted symbol strips with Fisher-Yates shuffling
- Persistent credits saved via `PlayerPrefs`
- Out-of-credits restart popup
- Sound effects and win pulse animation

## Technical Approach
- **Deterministic Outcome Separation:** Each reel builds a shuffled strip from weighted `SymbolData` ScriptableObjects. `System.Random` determines the final stop indices *before* the spin animation starts, ensuring visuals never affect the RNG result.
- **Recycled UI Pooling:** Each reel recycles four `Image` cells using an `AnimationCurve` for smooth acceleration, overshoot, and settling.
- **Data-Driven Design:** Symbols, weights, and multipliers are stored as ScriptableObjects so odds and payouts can be tuned in the Inspector without modifying code.
- **Decoupled Architecture:** Game logic (`SlotMachine`), reel rendering (`Reel`), UI (`SlotHud`), and audio (`SlotAudio`) are separated into focused scripts using C# events.
- **Math Model:** Each reel strip has 10 stops, yielding a 10% hit rate and a 92% expected return (simulation only, not a certified gambling RNG).