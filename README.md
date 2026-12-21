# Rambo Game (Unity 2D + C#)

2D side-scrolling run-and-gun **Rambo Game** project roadmap, technology breakdown, and GitHub issue tracker — built exclusively with **Unity 2D (URP)** and **C#**.

> All game code, artwork, and UI are custom-built by the repository owner following the issue tracker below.

---

## Technology & Framework Breakdown (100% Unity + C#)

```mermaid
pie showData
    title Unity 2D (URP) + C# Stack Share
    "C# Gameplay, Combat & AI Scripts" : 42
    "Unity 2D Physics, URP 2D & Cinemachine" : 20
    "Unity 2D Tilemap, Rule Tiles & Prefabs" : 14
    "Unity UI (UGUI / UI Toolkit) & Input System" : 12
    "Audio Mixer, Particles & 2D Shader Graph" : 8
    "C# JSON / PlayerPrefs & Build Pipeline" : 4
```

| Technology / Unity Framework | Share | Visual | Scope in Project | Linked Issues |
|---|---:|---|---|---|
| **C# Gameplay, Combat & AI Scripts** | **42%** | `████████░░` | Player state machine, `ScriptableObject` weapons, projectile pooling, enemy & boss AI | [#1](../../issues/1), [#2](../../issues/2), [#4](../../issues/4)–[#9](../../issues/9), [#11](../../issues/11) |
| **Unity 2D Physics, URP 2D & Cinemachine** | **20%** | `████░░░░░░` | `Rigidbody2D` / raycasts, Pixel Perfect Camera, look-ahead, arena lock & screen shake | [#2](../../issues/2), [#3](../../issues/3), [#6](../../issues/6), [#8](../../issues/8) |
| **Unity 2D Tilemap, Rule Tiles & Prefabs** | **14%** | `███░░░░░░░` | `TilemapCollider2D`, `PlatformEffector2D`, parallax layers, checkpoints, explosive barrels | [#10](../../issues/10), [#11](../../issues/11) |
| **Unity UI (UGUI / UI Toolkit) & Input System** | **12%** | `██░░░░░░░░` | Event-driven HUD, menus, boss HP bar, pause/game-over, keyboard & gamepad actions | [#1](../../issues/1), [#12](../../issues/12) |
| **Audio Mixer, Particle System & 2D Shader Graph** | **8%** | `██░░░░░░░░` | Master/Music/SFX channels, muzzle flashes, explosions, shell casings, hit-flash shader | [#13](../../issues/13) |
| **C# JSON / `PlayerPrefs` & Build Pipeline** | **4%** | `█░░░░░░░░░` | High scores, unlocked stages, difficulty presets, Windows/Linux/macOS release builds | [#14](../../issues/14) |

### Core Unity Packages
- **Universal Render Pipeline (URP 2D)** + **2D Pixel Perfect Camera**
- **Cinemachine** (side-scrolling follow, look-ahead, boss arena lock, impulse shake)
- **Unity Input System** (`InputActionAsset` for Keyboard + Gamepad)
- **2D Tilemap Extras** (Rule Tiles & Animated Tiles)
- **UGUI / UI Toolkit** + **Unity Audio Mixer**

---

## Development Roadmap (5 Phases · 14 Issues)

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
