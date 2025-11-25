# cs415-4creditproject

A Unity 2D arcade "collect & avoid" game for CS415 4-credit coursework.

## Game Overview

**Energy Orb Rush** is a fast-paced 2D arcade game where you collect energy orbs while avoiding hazards in a single-screen arena. The game features escalating difficulty with a 60-second timer. Your goal is to achieve the highest score possible!

### Key Features
- Top-down 2D single-screen arena gameplay
- Collect energy orbs to increase your score (+1 per orb)
- Avoid hazards that patrol the arena (collision = -5 seconds)
- Escalating difficulty: spawn rates increase and hazards get faster every 20 seconds
- Personal best tracking (saved via PlayerPrefs)
- Arcade-style physics with smooth movement controls

## Project Information

- **Engine**: Unity 2022/2023 LTS (2D template)
- **Platform**: Windows PC desktop build
- **Genre**: Arcade "collect & avoid"

## Game Controls

- **WASD** or **Arrow Keys**: Move the player
- **Mouse**: Navigate UI menus

## How to Play

1. **Start**: Press the "Start Game" button on the main menu
2. **Collect**: Move around the arena to collect glowing energy orbs (+1 score each)
3. **Avoid**: Dodge red hazards that patrol the arena
4. **Survive**: Keep collecting until the 60-second timer runs out
5. **Score**: Try to beat your personal best!

### Game Rules

- **Win Condition**: Achieve the highest score possible before time expires
- **Penalty**: Colliding with a hazard deducts 5 seconds from the timer
- **Game Over**: When the timer reaches zero
- **Difficulty**: Every 20 seconds, orbs spawn faster and hazards move quicker

## Unity Setup Instructions

### 1. **Create Game Objects** (In Unity Editor)

#### Player Setup:
1. Create a 2D Sprite GameObject named "Player"
2. Add a **Circle Collider 2D** (or Capsule Collider 2D)
3. Add a **Rigidbody2D** (set Gravity Scale to 0, enable Continuous collision detection)
4. Attach the `PlayerController.cs` script
5. Tag it as "Player"
6. Give it a colored sprite (e.g., green circle)

#### Energy Orb Prefab:
1. Create a 2D Sprite GameObject named "EnergyOrb"
2. Add a **Circle Collider 2D** and set it as a **Trigger**
3. Attach the `EnergyOrb.cs` script
4. Tag it as "EnergyOrb"
5. Give it a bright sprite (e.g., yellow/cyan circle)
6. Save as Prefab in `Assets/Prefabs/`

#### Hazard Prefab:
1. Create a 2D Sprite GameObject named "Hazard"
2. Add a **Circle Collider 2D** (NOT a trigger)
3. Add a **Rigidbody2D** (set Gravity Scale to 0)
4. Attach the `Hazard.cs` script
5. Tag it as "Hazard"
6. Give it a dangerous-looking sprite (e.g., red circle/triangle)
7. In the script settings, you can:
   - Leave "Use Waypoints" unchecked for bouncing behavior
   - OR create empty GameObjects as waypoints and assign them for patrol behavior
8. Save as Prefab in `Assets/Prefabs/`

#### Arena Setup:
1. Create a **Tilemap** or use **Sprite** walls to bound the play area
2. Add **Tilemap Collider 2D** or **Box Collider 2D** components
3. Tag walls as "Wall"
4. Recommended play area: approximately 16x9 units

#### Manager Setup:
1. Create an empty GameObject named "GameManager"
2. Attach the `GameManager.cs` script
3. (Optional) Add an **Audio Source** component for sound effects

4. Create an empty GameObject named "Spawner"
5. Attach the `Spawner.cs` script
6. In the Inspector:
   - Assign the **EnergyOrb Prefab** to "Energy Orb Prefab"
   - Assign the **Hazard Prefab** to "Hazard Prefab"
   - Set spawn area bounds to match your arena (e.g., min: -8,-4, max: 8,4)

#### UI Setup (Canvas):
1. Create a **Canvas** (set to Screen Space - Overlay)
2. Add a UI GameObject named "UIManager" with the `UIManager.cs` script
3. Create UI elements:

**HUD (always visible):**
   - TextMeshPro for Score (top-left)
   - TextMeshPro for Timer (top-right)

**Main Menu Panel:**
   - Panel GameObject
   - "Start Game" Button
   - TextMeshPro for Personal Best display
   - Title text

**Game Over Panel:**
   - Panel GameObject (initially disabled)
   - TextMeshPro for "Final Score"
   - TextMeshPro for "NEW BEST!" (initially disabled)
   - "Restart" Button
   - "Quit" Button

4. Assign all UI elements to the `UIManager` script in the Inspector

### 2. **Tags Setup**
Create these tags in Unity (Edit → Project Settings → Tags):
- `Player`
- `EnergyOrb`
- `Hazard`
- `Wall`

### 3. **Camera Setup**
- Set the Main Camera to **Orthographic** projection
- Set Size to 5-6 (adjust based on your arena size)
- Position it at (0, 0, -10)

## Scripts Overview

### Core Scripts

- **`PlayerController.cs`**: Handles player movement (WASD/Arrows), collision detection with orbs and hazards, visual hit flash effect
- **`GameManager.cs`**: Manages game state, score, timer, personal best tracking, round flow (start/end), and audio
- **`UIManager.cs`**: Updates HUD elements, manages menu panels, handles button clicks
- **`Spawner.cs`**: Spawns energy orbs and hazards at intervals, implements difficulty ramping, tracks spawned objects
- **`EnergyOrb.cs`**: Visual effects for orbs (rotation, pulsing animation)
- **`Hazard.cs`**: Patrol behavior (waypoints or bounce mode), collision handling

## File Structure

```
Assets/
├── Scenes/
│   └── SampleScene.unity (Main game scene)
├── Scripts/
│   ├── PlayerController.cs
│   ├── GameManager.cs
│   ├── UIManager.cs
│   ├── Spawner.cs
│   ├── EnergyOrb.cs
│   └── Hazard.cs
├── Prefabs/ (create this folder)
│   ├── EnergyOrb.prefab
│   └── Hazard.prefab
└── Sprites/ (create and add your sprites here)
```

## Development Timeline

- ✅ **Nov 7-10**: Unity project setup, basic movement & collisions, UI framework
- ✅ **Nov 11-14**: Orb/hazard mechanics, spawner system, difficulty ramping
- **Nov 15-20**: Round flow, game over panel, restart functionality, audio
- **Nov 21-27**: Visual polish, particles, hit effects, tuning
- **Nov 28-Dec 3**: Final build, gameplay video, submission

## Building for Windows

1. Open **File → Build Settings**
2. Select **PC, Mac & Linux Standalone**
3. Set Target Platform to **Windows**
4. Click **Build** and choose output folder
5. Share the resulting `.exe` file with the `_Data` folder

## Gameplay Tips

- Keep moving! Standing still makes you an easy target
- Watch the timer - don't let it run out!
- Hazards get faster over time - adapt your strategy
- Try to collect orbs efficiently in clusters
- Brief hit flash indicates hazard collision - reposition quickly!

## Technical Notes

- Uses Unity's built-in 2D physics (Rigidbody2D, Collider2D)
- Personal best stored in PlayerPrefs
- Difficulty increases every 20 seconds (configurable in Spawner)
- Optional camera shake on hazard hit for extra juice
- All spawn rates and penalties are configurable in Inspector

## Credits

Developed by RLin8103 for CS415 4-Credit Project  
University of Illinois - MCS Program

## License

Educational project for CS415 coursework.
