# Bullet Hell Game - Development Log

## Overview
This is a 2D top-down bullet hell game developed in Unity. The player controls a character on the left side of the screen, dodging bullets and shooting enemies that spawn on the right. The game features multiple levels, phases, bosses, and a variety of enemy types.

## Features Implemented

### 1. Core Mechanics
- **Player Controller:**
  - Movement: WASD / Arrow Keys.
  - Shooting: Left Mouse Button (Hold to fire).
  - Health System: 3 HP with invincibility frames after taking damage.
  - Visuals: Player is Cyan, Bullets are Orange.
  - Fire Point: Bullets spawn from the center of the player.
- **Enemy System:**
  - Spawning: Enemies spawn on the right 20% of the screen.
  - Movement: Enemies wander within the right side of the arena.
  - Types:
    - **Normal Enemy (Red):** Basic behavior.
    - **Fast Enemy (Orange):** Faster movement.
    - **Hard Enemy (Blue):** Slower but higher health.
  - Death Effects: Enemies explode into white particles upon death.
- **Bullet System:**
  - Object Pooling: Efficiently reuses bullet objects to prevent lag.
  - Colors: Player bullets are Orange, Enemy bullets are White.
  - Collision: Bullets damage targets and disappear on impact.

### 2. Level & Progression System
- **Structure:**
  - **Level 1:** 3 Phases (Easy) -> Boss 1 (Green).
  - **Level 2:** 3 Phases (Easy/Medium) -> Boss 2 (Yellow).
  - **Level 3:** 3 Phases (Medium/Hard) -> Final Boss (Purple).
- **Phases:** Each level consists of 3 phases with increasing difficulty.
- **Progression:**
  - Players must defeat all enemies in a wave to advance to the next phase.
  - Defeating Boss 1 and Boss 2 drops "Key Parts" required to unlock Level 3.
- **UI Announcements:** Large text displays "Level X" and "Phase Y" at the start of each section.

### 3. Boss Mechanics
- **Boss 1 (Green):**
  - **Normal Attack:** Radial burst of bullets.
  - **Tracking Attack:** Fires bullets directly at the player.
  - **Bomb Attack:** Throws a black bomb that arcs to the player's position, waits 2 seconds, then explodes into a ring of bullets.
- **Boss 2 (Yellow) & Final Boss (Purple):**
  - Currently use a standard radial bullet pattern (can be expanded).
  - Higher health pools (60 and 100 respectively).

### 4. UI & Game Loop
- **Start Screen:** Simple "START GAME" button.
- **HUD:** Displays Score and Time (Top-Left).
- **Game Over Screen:**
  - Displays "MAALESEF KAYBETTİN TEKRARDAN DENE".
  - Options: "TEKRAR DENE" (Restart) and "MENÜYE DÖN" (Return to Menu).
- **Score System:** Points awarded for killing enemies.

## Technical Details
- **Input System:** Uses Unity's New Input System.
- **Architecture:** Modular scripts for Player, Enemies, Bullets, and Managers.
- **Data:** Wave and Level configurations are stored in ScriptableObjects for easy editing.

## Recent Updates
- **Visuals:** Updated enemy colors to be distinct (Red, Orange, Blue, Green, Yellow, Purple).
- **Difficulty:** Increased enemy health and spawn counts for a tougher challenge.
- **Fixes:** Corrected bullet spawn positions and colors. Added death particle effects.

## How to Play
1.  Click "START GAME".
2.  Move with WASD.
3.  Hold Left Mouse Button to shoot.
4.  Dodge enemy bullets (White) and bombs.
5.  Defeat all enemies to progress.
6.  Kill bosses to get keys and win!
