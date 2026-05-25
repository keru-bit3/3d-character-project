# 3D Character Project - Hiro

A Unity-based 3D character controller featuring **Hiro** (The Fallen Animator) with basic movement mechanics.

## Features
- ✅ 3D Character Model (Hiro inspired design - red spiky hair, black outfit, gold details)
- ✅ Player Movement (WASD/Arrow Keys)
- ✅ Jumping Mechanic with cooldown
- ✅ Running/Sprint Mode (Shift)
- ✅ Smooth Third-Person Camera Follow
- ✅ Ground Detection & Physics
- ✅ Animation System Ready
- ✅ Procedurally Generated Character Model (placeholder)

## Controls
- **W/A/S/D** or **Arrow Keys** - Move around
- **Space** - Jump
- **Left Shift** - Sprint/Run
- **Mouse** - Look around (Third-person camera)

## Project Requirements
- Unity 2022.3 LTS or newer
- No additional packages required

## Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/keru-bit3/3d-character-project.git
cd 3d-character-project
```

### 2. Open in Unity
1. Open Unity Hub
2. Click "Open Project"
3. Select the `3d-character-project` folder
4. Wait for Unity to import all files

### 3. Run the Game
1. Open the `MainScene` from `Assets/Scenes/MainScene.unity`
2. Press the **Play** button in the Unity Editor
3. Use WASD to move and Space to jump!

## Project Structure
```
3d-character-project/
├── Assets/
│   ├── Scripts/
│   │   ├── PlayerController.cs          # Movement and jumping
│   │   ├── CharacterAnimator.cs         # Animation handling
│   │   ├── CameraController.cs          # Third-person camera
│   │   ├── CharacterModelGenerator.cs   # Procedural character creation
│   │   └── GameManager.cs               # Scene initialization
│   ├── Models/
│   │   └── Hiro/                        # Place custom 3D models here
│   │       ├── HiroCharacter.fbx        # (TO BE ADDED)
│   │       └── Materials/
│   ├── Scenes/
│   │   └── MainScene.unity              # Main gameplay scene
│   └── Prefabs/
│       └── Player.prefab                # (TO BE CREATED)
├── ProjectSettings/
├── .gitignore
└── README.md
```

## Script Overview

### PlayerController.cs
Handles all player movement, jumping, and physics:
- Walk speed: 5 units/sec
- Sprint speed: 10 units/sec
- Jump force: 5 units
- Ground detection system
- Air control multiplier

### CharacterAnimator.cs
Manages character animation states:
- Idle, Walk, Run, Jump animations
- Smooth direction blending
- Character rotation towards movement direction
- Support for ability animations

### CameraController.cs
Third-person camera system:
- Follows player at distance
- Mouse look controls
- Smooth camera movement
- Clamped vertical rotation

### CharacterModelGenerator.cs
Procedurally generates the character model:
- Head, body, arms, and legs
- Red spiky hair
- Black outfit coloring
- Physics colliders and rigidbody

### GameManager.cs
Initializes the game scene:
- Spawns player character
- Sets up camera
- Configures scene layers

## Customization

### Replace with Your 3D Model
1. Export Hiro character as **FBX** format
2. Place in `Assets/Models/Hiro/HiroCharacter.fbx`
3. Update `CharacterModelGenerator.cs` to use your model
4. Set up animations (Idle, Walk, Run, Jump)

### Adjust Movement Parameters
In the Unity Inspector:
- Select the Player object
- Adjust values in PlayerController script
  - Walk Speed
  - Sprint Speed
  - Jump Force
  - Ground Drag

## Next Steps
1. ✅ Basic movement working
2. 🔲 Import custom Hiro 3D model
3. 🔲 Add character animations (Idle, Walk, Run, Jump)
4. 🔲 Implement ability system
5. 🔲 Add combat mechanics
6. 🔲 Create level/environment

## Character Design Reference
**Hiro - The Fallen Animator**
- Red spiky hair with dark roots
- Black coat with gold chain details
- Purple energy effects (for future abilities)
- Anime-inspired character design
- Height: 178 cm
- Class: Genga

## Credits
Character design: Hiro from "The Fallen Animator"
Developed with: Unity Engine

## License
This project is for educational and development purposes.
