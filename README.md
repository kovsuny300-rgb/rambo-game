# Rambo Game (Unity 2D + C#)

2D side-scrolling run-and-gun **Rambo Game** project roadmap, architecture documentation, and GitHub issue tracker — built exclusively with **Unity 2D (URP)** and **C#**.

> **Rambo: Angkor Forest** — 16-bit retro pixel-art run-and-gun featuring a **Khmer Krama commando hero** battling across a **Cambodian jungle forest & Angkor Wat 5-tower golden skyline**.

### Play Live Online (16-Bit Web Edition)
**[Play Rambo: Angkor Forest in your browser](https://kovsuny300-rgb.github.io/rambo-game/)** — deployed on GitHub Pages (keyboard, mouse & mobile touch controls).

### Quick Start in Unity 6 (1-Click Build & Play)
1. Clone this repository (`git clone https://github.com/kovsuny300-rgb/rambo-game.git`) and open the folder in **Unity Hub → Add project from disk** with **Unity 6 LTS (`6000.0`)**.
2. In Unity's top menu bar, click **`Tools → Rambo Angkor → Build All Scenes & Assets (16-Bit Pixel)`**.
   - Exports crisp `FilterMode.Point` (`16 PPU`) pixel-art PNGs for Khmer Rambo, Angkor Wat skyline, Cambodian forest, enemies, bosses, and props.
   - Generates all Weapon & Difficulty `ScriptableObject` assets and builds `MainMenu.unity`, `Stage01_AngkorForest.unity`, and `Stage02_TempleOutpost.unity` into Build Settings.
3. Press **Play** in Unity! (Controls: `A/D` or Arrows Move, `W/S` 8-Dir Aim/Crouch, `Space/Z` Jump, `S+Space` Drop Through Bamboo Bridge, `J/X/Left Click` Shoot, `K/G/Right Click` Frag Grenade, `L/E` Khmer Kampit Knife, `Q/Tab` Switch Weapon, `Shift` Aim Lock, `Esc/P` Pause.)

---

## Table of Contents

- [Languages & Unity Stack](#languages--unity-stack)
- [Architecture Overview](#architecture-overview)
- [Layer Responsibilities](#layer-responsibilities)
- [Project and Folder Structure](#project-and-folder-structure)
- [Visual Studio + Unity Setup](#visual-studio--unity-setup)
- [Development Roadmap](#development-roadmap)

---

## Languages & Unity Stack

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="./docs/tech-stack-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="./docs/tech-stack-light.svg" />
  <img alt="Languages & Unity Stack Breakdown" src="./docs/tech-stack-light.svg" />
</picture>

| Technology / Unity Framework | Share | Scope in Project | Linked Issues |
|---|---:|---|---|
| **C# Gameplay, Combat & AI Scripts** | **42.0%** | Player state machine, `ScriptableObject` weapons, projectile pooling, enemy & boss AI | [#1](../../issues/1), [#2](../../issues/2), [#4](../../issues/4)–[#9](../../issues/9), [#11](../../issues/11) |
| **Unity 2D Physics, URP 2D & Cinemachine** | **20.0%** | `Rigidbody2D` / raycasts, Pixel Perfect Camera, look-ahead, arena lock & screen shake | [#2](../../issues/2), [#3](../../issues/3), [#6](../../issues/6), [#8](../../issues/8) |
| **Unity 2D Tilemap, Rule Tiles & Prefabs** | **14.0%** | `TilemapCollider2D`, `PlatformEffector2D`, parallax layers, checkpoints, explosive barrels | [#10](../../issues/10), [#11](../../issues/11) |
| **Unity UI (UGUI / UI Toolkit) & Input System** | **12.0%** | Event-driven HUD, menus, boss HP bar, pause/game-over, keyboard & gamepad actions | [#1](../../issues/1), [#12](../../issues/12) |
| **Audio Mixer, Particle System & 2D Shader Graph** | **8.0%** | Master/Music/SFX channels, muzzle flashes, explosions, shell casings, hit-flash shader | [#13](../../issues/13) |
| **C# JSON / `PlayerPrefs` & Build Pipeline** | **4.0%** | High scores, unlocked stages, difficulty presets, Windows/Linux/macOS release builds | [#14](../../issues/14) |

### Core Unity Packages
- **Universal Render Pipeline (URP 2D)** + **2D Pixel Perfect Camera**
- **Cinemachine** (side-scrolling follow, look-ahead, boss arena lock, impulse shake)
- **Unity Input System** (`InputActionAsset` for Keyboard + Gamepad)
- **2D Tilemap Extras** (Rule Tiles & Animated Tiles)
- **UGUI / UI Toolkit** + **Unity Audio Mixer**

---

## Architecture Overview

The game uses a **modular, event-driven Unity 2D + C# architecture** so gameplay simulation stays cleanly decoupled from UI, Audio, and VFX. This lets you build, restyle, or swap UI screens and animations without modifying core combat or physics scripts.

```mermaid
flowchart TB
    Input["Unity Input System (Keyboard / Gamepad)"] --> Player["Player Layer (RamboController & State Machine)"]
    Player --> Combat["Combat Layer (8-Dir Aim, Weapons, Object Pool)"]
    Combat --> World["World & AI Layer (Enemies, Turrets, Bosses, Destructibles)"]
    Player --> Events["C# Events / ScriptableObject Channels"]
    Combat --> Events
    World --> Events
    Events --> UI["UI & HUD Layer (Main Menu, HP, Ammo, Boss Bar)"]
    Events --> AudioVFX["Audio & VFX Layer (AudioMixer, Particles, Camera Shake)"]
    Core["Core Systems (GameManager, Checkpoints, Scene & Save)"] --> Player
    Core --> World
    Core --> UI
    Data["ScriptableObject Data (Weapons, Enemies, Difficulty)"] --> Combat
    Data --> World
    Data --> Core
```

### Key Architectural Patterns
- **Finite State Machine (FSM):** Drives both Rambo (`Idle`, `Run`, `Jump`, `Fall`, `Crouch`, `Hurt`, `Dead`) and enemies/bosses (`Patrol`, `Alert`, `Attack`, `PhaseTransition`, `Dead`) with predictable transitions.
- **Data-Driven `ScriptableObject` Configs:** Weapon stats, enemy stats, and difficulty presets live as Unity assets rather than hard-coded constants, making balancing fast in the Inspector.
- **Object Pooling (`UnityEngine.Pool`):** Recycles bullets, grenades, muzzle flashes, shell casings, and hit sparks to eliminate GC spikes during heavy firefights.
- **Event-Driven UI & Audio:** Gameplay systems raise C# events (`OnHealthChanged`, `OnWeaponChanged`, `OnBossHpChanged`, `OnExplosion`) that HUD, Audio, and Camera Shake subscribe to—zero circular references.
- **Shared Damage Contract (`IDamageable` / `HealthComponent`):** Player, infantry, turrets, vehicles, bosses, crates, and explosive barrels all use one consistent damage/hit-feedback pipeline.

---

## Layer Responsibilities

| Layer | Namespace / Location | Responsibilities | Must NOT Do | Issues |
|---|---|---|---|---|
| **Input** | `RamboGame.Input` (`Assets/Scripts/Input`) | Reads Unity Input System actions (`Move`, `Aim`, `Jump`, `Fire`, `Grenade`, `Melee`, `Pause`) and exposes normalized input state | Contain physics, movement math, or UI navigation logic | [#1](../../issues/1) |
| **Player** | `RamboGame.Player` (`Assets/Scripts/Player`) | Handles Rambo's FSM, running, variable jumping, crouching hitbox, one-way platform drop-through, i-frames, and animation triggers | Directly update HUD text/bars or load scenes | [#2](../../issues/2), [#6](../../issues/6) |
| **Combat** | `RamboGame.Combat` (`Assets/Scripts/Combat`) | Manages 8-directional aiming, muzzle offsets, weapon switching, ammo tracking, pooled projectiles, melee knife, grenades, and AoE splash damage | Depend on specific enemy classes (damage goes through `IDamageable`) | [#4](../../issues/4), [#5](../../issues/5) |
| **Enemies & Bosses** | `RamboGame.Enemies` (`Assets/Scripts/Enemies`) | Base enemy AI, viewport activation, infantry behaviors, turrets, landmines, vehicles, and multi-phase stage boss controllers | Directly manipulate Player internals or HUD elements | [#7](../../issues/7), [#8](../../issues/8), [#9](../../issues/9) |
| **Camera & Level** | `RamboGame.Camera` / `RamboGame.Level` (`Assets/Scripts/Camera`, `Level`) | Cinemachine follow/look-ahead, bounds clamping, arena/boss locks, parallax scrolling, checkpoints, destructibles, barrels, POWs, and pickups | Hold global game progression or menu state | [#3](../../issues/3), [#10](../../issues/10), [#11](../../issues/11) |
| **UI & HUD** | `RamboGame.UI` (`Assets/Scripts/UI`) | Subscribes to gameplay events to render HUD (HP, lives, weapon, ammo, score, boss bar) and drives Main Menu, Pause, Stage Clear, and Game Over screens | Run physics, combat calculations, or enemy AI | [#12](../../issues/12) |
| **Audio & VFX** | `RamboGame.Audio` / `RamboGame.VFX` (`Assets/Scripts/Audio`, `VFX`) | Manages `AudioMixer` channels (Master/Music/SFX), SFX throttling, music crossfades, particle bursts, hit-flash shaders, and camera shake impulses | Alter gameplay outcomes or entity HP | [#13](../../issues/13) |
| **Core Systems & Data** | `RamboGame.Systems` / `RamboGame.Data` (`Assets/Scripts/Systems`, `Data`) | Game loop state (`Playing`, `Paused`, `GameOver`), scene transitions, score tallying, `ScriptableObject` definitions, and JSON/`PlayerPrefs` save persistence | Contain per-frame character physics or weapon firing math | [#1](../../issues/1), [#14](../../issues/14) |

---

## Project and Folder Structure

```text
rambo-game/
├── Assets/
│   ├── Art/
│   │   ├── Sprites/
│   │   │   ├── Player/              # Rambo sprite sheets & animations
│   │   │   ├── Enemies/             # Grunts, snipers, heavies, vehicles, bosses
│   │   │   ├── Weapons/             # Guns, bullets, grenades, pickups
│   │   │   ├── Tilesets/            # Jungle, river, outpost tiles & Rule Tiles
│   │   │   └── VFX/                 # Muzzle flashes, explosions, smoke, sparks
│   │   ├── Backgrounds/             # Multi-layer parallax jungle & base art
│   │   ├── Shaders/                 # 2D URP hit-flash & outline Shader Graphs
│   │   └── UI/                      # HUD icons, menus, fonts, health bars
│   ├── Audio/
│   │   ├── Mixers/                  # MainAudioMixer (Master, Music, SFX)
│   │   ├── Music/                   # Title, Stage BGM, Boss BGM, fanfare
│   │   └── SFX/                     # Gunfire, explosions, knife, footsteps, UI
│   ├── Input/                       # RamboInputActions.inputactions
│   ├── Prefabs/
│   │   ├── Player/                  # Rambo player prefab
│   │   ├── Combat/                  # Bullets, rockets, grenades, knife hitbox
│   │   ├── Enemies/                 # Soldiers, turrets, mines, jeep, bosses
│   │   ├── Environment/             # Checkpoints, crates, red barrels, POWs, pickups
│   │   ├── Camera/                  # Cinemachine & arena-lock trigger prefabs
│   │   └── UI/                      # HUD canvas, Pause, Stage Clear, Game Over
│   ├── Scenes/
│   │   ├── Bootstrap.unity          # Persistent managers & audio initialization
│   │   ├── MainMenu.unity           # Title, Stage Select, Options, High Scores
│   │   ├── Stage01_Jungle.unity     # Stage 1: Jungle Insertion + Boss
│   │   ├── Stage02_Outpost.unity    # Stage 2: Enemy Outpost / POW Camp + Boss
│   │   └── Sandbox.unity            # Movement, weapon & enemy test arena
│   ├── ScriptableObjects/
│   │   ├── Weapons/                 # M60, HeavyMG, Spread, RPG, Special configs
│   │   ├── Enemies/                 # Enemy stat blocks & loot tables
│   │   └── Difficulty/              # Recruit, Commando, Rambo presets
│   └── Scripts/
│       ├── Audio/                   # AudioManager & SFX event listeners
│       ├── Camera/                  # CameraController, ArenaLockZone, Shake
│       ├── Combat/
│       │   └── WeaponSystem.cs      # 8-dir aim, weapons, pooling, grenades
│       ├── Data/                    # ScriptableObject definitions & IDamageable
│       ├── Enemies/
│       │   └── EnemyBase.cs         # Base AI, infantry, vehicles, BossController
│       ├── Input/                   # InputReader wrapper around Input System
│       ├── Level/                   # Parallax, Checkpoint, Barrel, POW, Pickup
│       ├── Player/
│       │   └── RamboController.cs   # Player FSM, movement, crouch, Health/Lives
│       ├── Systems/
│       │   └── GameManager.cs       # Game state, SceneLoader, SaveSystem (JSON)
│       ├── UI/
│       │   └── HudController.cs     # HUD, Boss Bar, Pause & Menu controllers
│       └── VFX/                     # HitFlash, ParticlePool, ExplosionEffect
├── docs/
│   ├── tech-stack-light.svg         # GitHub-style Unity + C# stack bar (light)
│   └── tech-stack-dark.svg          # GitHub-style Unity + C# stack bar (dark)
├── Packages/                        # Unity manifest.json (URP 2D, Cinemachine, Input)
├── ProjectSettings/                 # Unity 2D physics layers, tags, fixed timestep
├── .gitignore                       # Unity ignore rules (Library/, Temp/, Build/)
└── README.md                        # Project overview, architecture & roadmap
```

---

## Visual Studio + Unity Setup

1. Install **Visual Studio Community** with the **Game development with Unity** workload (includes C#/.NET tooling and Visual Studio Tools for Unity).
2. In Visual Studio, choose **Clone a repository** and enter:
   ```text
   https://github.com/kovsuny300-rgb/rambo-game.git
   ```
3. Open **Unity Hub** and initialize/link your Unity 2D (URP) project in this folder *(Unity will generate `Packages/` and `ProjectSettings/` automatically alongside the pre-created `Assets/` folders)*.
4. In Unity, verify **Window → Package Manager → Visual Studio Editor** is installed, then go to **Edit → Preferences → External Tools** and set **External Script Editor** to **Microsoft Visual Studio** → **Regenerate project files**.
5. Click **Assets → Open C# Project** (or double-click any script under `Assets/Scripts/`) to start coding and debugging in Visual Studio from [Issue #1](../../issues/1).

---

## Development Roadmap

### Phase 1: Setup & Core Movement
- [#1](../../issues/1) `[Setup]` Initialize project structure, game loop, and asset pipeline
- [#2](../../issues/2) `[Core]` Implement Rambo player movement, jumping, crouching, and collision physics
- [#3](../../issues/3) `[Core]` Build 2D side-scrolling camera with look-ahead, bounds, and arena lock

### Phase 2: Combat & Weapons
- [#4](../../issues/4) `[Combat]` Implement 8-directional aiming, shooting, and projectile pooling
- [#5](../../issues/5) `[Combat]` Build Rambo weapon arsenal, ammo system, and melee knife/grenades
- [#6](../../issues/6) `[Combat]` Implement player health, lives, invulnerability frames, and respawn logic

### Phase 3: Enemies, AI & Bosses
- [#7](../../issues/7) `[Enemies]` Create base enemy AI framework and grunt/sniper/heavy soldier types
- [#8](../../issues/8) `[Enemies]` Add mounted turrets, landmines, and enemy vehicles (jeep/helicopter)
- [#9](../../issues/9) `[Enemies]` Design and implement multi-phase stage Boss encounters

### Phase 4: Levels, Environment & Pickups
- [#10](../../issues/10) `[Levels]` Build level tilemap system, parallax jungle/base backgrounds, and checkpoints
- [#11](../../issues/11) `[Levels]` Add destructible cover, explosive barrels, POW rescue objectives, and power-ups

### Phase 5: UI/HUD, Audio & Polish
- [#12](../../issues/12) `[UI/HUD]` Design Main Menu, HUD (HP, lives, weapon, ammo, score), Pause, and Game Over screens
- [#13](../../issues/13) `[Audio/VFX]` Integrate gunfire/explosion SFX, action soundtrack, particles, and screen shake
- [#14](../../issues/14) `[Polish]` Add save/high-score persistence, difficulty settings, playtest balancing, and release build
