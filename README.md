# Directional Combat

A single-player directional combat prototype built in **Unity** and **C#**, inspired by *Punch-Out!!*. Designed with a focus on clean architecture, SOLID principles, event-driven decoupling, and responsive game feel.



https://github.com/user-attachments/assets/26953c5f-b9ba-48da-9049-6d5992d72115

*Recommended: watch with sound on for combat SFX.*

---

## Gameplay Overview

1. **Pre-Combat Training:** On first launch, an interactive checklist lets the player practice leaning, blocking, and dodging (with a **Skip** option). Subsequent match restarts bypass the tutorial automatically.
2. **Telegraphed Enemy Sequences:** The enemy selects weighted attack sequences defined as `ScriptableObject` assets (`Basic`, `Extended`, `Quick`). Each strike features a directional wind-up, tension shake, and a clear reaction **Flash** before impact.
3. **Directional Defense:** Match the enemy's attack direction (`Up`, `Down`, `Left`, `Right`) and time either a **Block** (wider window, 15% chip damage) or a **Dodge** (tighter window, 0% damage) on the flash.
4. **Vulnerable Window & Sweet Spot:** After completing a sequence, the enemy becomes vulnerable. A timing bar appears—landing an attack inside the **Sweet Spot** zone deals critical damage.

---

## Controls

Full support for both **Keyboard** and **Gamepad** via Unity's **New Input System**.

| Action | Keyboard | Gamepad (Xbox / PS) |
| :--- | :--- | :--- |
| **Lean / Direction** | `W` `A` `S` `D` | `Left Stick` |
| **Block** | `Direction + K` | `Direction + X (Square)` |
| **Dodge** | `Direction + Space` | `Direction + A (Cross)` |
| **Attack** | `J` | `RT (R2)` |

---

## Architecture & Technical Highlights

The codebase is organized into focused namespaces (`DirectionalCombat.Core`, `.Combat`, `.Data`, `.Input`, `.UI`, `.Audio`) with strict separation of concerns:

- **Event-Driven Decoupling:** Core combat classes (`PlayerCombat`, `EnemyCombat`) expose C# events (`OnAttackTelegraphed`, `OnBlockSucceeded`, `OnVulnerableStarted`, `OnHealthChanged`, etc.) and have zero direct references to UI, visuals, or audio.
- **Data-Driven Design:** Enemy patterns, timings, and damage values are configured via `AttackSequenceSO` (`ScriptableObject`) and selected using weighted randomization (`WeightedAttackSequence`), allowing designers to add or tune patterns without modifying code.
- **Input Abstraction:** `InputReader` implements `PlayerInputActions.ICombatActions` and translates raw Unity Input System callbacks into clean domain events.
- **Dedicated Presentation Layers:**
  - `PlayerVisuals` & `EnemyVisuals` handle procedural motion, stance lerping, and hit/defense flashes.
  - `CombatAudioController` plays combat and match-end SFX with subtle pitch randomization.
  - `CombatHealthUI`, `SweetSpotUI`, `CombatTutorialController`, and `MatchEndUI` react independently to combat state changes.

---

## Project Structure

```text
Assets/_Project/
├── Audio/          # SFX assets
├── Data/           # AttackSequenceSO ScriptableObjects
├── Input/          # PlayerInputActions asset & generated C# class
├── Scenes/         # Main combat arena scene
└── Scripts/
    ├── Audio/      # CombatAudioController
    ├── Combat/     # PlayerCombat, EnemyCombat, PlayerVisuals, EnemyVisuals
    ├── Core/       # AttackDirection, IDamageable
    ├── Data/       # AttackSequenceSO
    ├── Input/      # InputReader
    └── UI/         # CombatHealthUI, SweetSpotUI, CombatTutorialController, MatchEndUI
```

---

## Getting Started

### Playable Build
Download the latest Windows build directly from the [Releases](https://github.com/JakubBanasik-sketch/DirectionalCombatDemo/releases) section, extract the archive, and run `Directional Combat.exe` (1280×720 windowed mode; press `Alt + Enter` for fullscreen).

### Run from Source
1. Clone the repository:
   ```bash
   git clone https://github.com/JakubBanasik-sketch/DirectionalCombatDemo.git
   ```
2. Open the project in **Unity 6 (`6000.3.29f1`)** via Unity Hub.
3. Open the main scene from `Assets/_Project/Scenes/` and press **Play**.

---

## Credits & License

- **Source Code:** Licensed under the [MIT License](LICENSE).
- **Audio Assets:** Third-party audio files are not covered by the MIT License and remain subject to their respective licenses:
  - Combat SFX: [Kenney.nl](https://kenney.nl/) (CC0 1.0 Universal)
  - Victory & Defeat SFX: [Pixabay](https://pixabay.com/) (Pixabay Content License)
