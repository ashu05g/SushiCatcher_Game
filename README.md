# 🍣 Sushi Catcher

> A fast-paced arcade game built in Unity 3D — throw chopsticks to catch flying sushi before it hits the ground. Time your aim, build combos, and chase the high score.

---
## 🎥 Demo Video
[![Watch Demo](https://img.shields.io/badge/Watch-Demo%20Video-red?style=for-the-badge&logo=github)](https://github.com/ashu05g/SushiCatcher_Game/releases/download/v01/CubeNinja_as_SushiCatcher.mp4)

![Gameplay Demo Preview](./pics/CubeNinja_as_SushiCatcher-ezgif.com-video-to-gif-converter.gif)
---

## 📸 Screenshots

### Main Menu
![Main Menu](./pics/MainMenu.png)
*Bamboo forest night scene with action splash art*

### Gameplay
![Gameplay](./pics/GamePlay.png)
*Sushi flying up from the bottom — aim and throw your chopstick*

### Game Over
![Game Over](./pics/GameOver.png)
*Final score and personal best displayed on game over*

---

## 🎮 Gameplay Overview

Sushi pieces launch upward from the bottom of the screen with randomized speed, spin, and position. You have a single chopstick — click anywhere on screen to throw it in that direction. If your chopstick intersects a sushi mid-flight, it stabs through and pins it. Miss too many and you lose all your lives. Catch sushi in quick succession to build a combo multiplier and rack up massive scores.

This is a pure skill-based aim game — there is no homing or magnetic targeting. You have to lead your throw and time it correctly, like throwing a dart at a moving target.

---

## 🕹️ Controls

| Action | Input |
|---|---|
| Throw chopstick | Left mouse click anywhere on screen |
| Navigate menus | Mouse click on buttons |

---

## ⚙️ Core Mechanics

### Chopstick Throw
- Clicking anywhere fires the chopstick from a fixed throw origin at the bottom center of the screen
- The chopstick flies straight toward the click point at high speed — no homing
- Multiple chopsticks can be in flight simultaneously
- Chopsticks that miss fly off screen and are automatically destroyed

### Sushi Types
Three sushi types spawn with weighted probability:

| Type | Spawn Rate | Points | Behavior |
|---|---|---|---|
| Common | 70% | +1 | Normal speed, standard sushi pieces |
| Rare | 20% | +3 | Slightly faster, higher value |
| Danger | 10% | -1 | Penalty for catching — let it pass |

### Stab & Fade Mechanic
When a chopstick hits a sushi:
1. The chopstick embeds into the sushi and both freeze in place
2. They hold pinned for 0.2 seconds
3. Both fade out together over 0.5 seconds and are destroyed

### Combo System
- Catching sushi starts a combo timer (0.8 second window)
- Each consecutive catch within the window increments the multiplier: ×1, ×2, ×3... up to ×8
- A yellow timer bar drains on screen showing how long the combo window remains
- Missing the window or letting sushi hit the ground resets the combo to zero
- Voice lines fire at combo milestones: *"Double!", "Triple!", "Amazing!"*

### Lives & Miss Penalty
- Player starts with 3 lives
- Any Common or Rare sushi that hits the kill zone at the bottom costs one life
- Danger sushi reaching the bottom costs nothing — it's the correct play to let them through
- Losing all 3 lives triggers Game Over

### High Score
- Personal best is saved locally using Unity's `PlayerPrefs`
- Displayed on both the Main Menu and the Game Over screen
- Persists between sessions

---

## 🗂️ Project Structure

```
SushiCatcher/
├── Assets/
│   ├── Scripts/
│   │   ├── SushiSpawner.cs        # Spawns sushi from bottom with weighted randomness
│   │   ├── SushiData.cs           # Defines sushi type and point value per prefab
│   │   ├── ChopstickProjectile.cs # Handles flight, stab detection, fade & destroy
│   │   ├── SushiCatcher.cs        # Reads mouse input, instantiates chopstick
│   │   ├── KillZone.cs            # Detects missed sushi, deducts life, resets combo
│   │   ├── GameManager.cs         # Singleton: score, lives, game over, high score save
│   │   ├── UIManager.cs           # Updates all UI elements (score, lives, combo, game over)
│   │   ├── ComboSystem.cs         # Tracks combo count, timer, multiplier, voice triggers
│   │   ├── AudioManager.cs        # Singleton: SFX, voice lines, background music
│   │   ├── GameOverManager.cs     # Restart and main menu button handlers
│   │   ├── MainMenuManager.cs     # Main menu logic, high score display, scene loading
│   │   └── Editor/
│   │       └── StartFromMainMenu.cs  # Editor script: always starts play from MainMenu
│   ├── Prefabs/
│   │   ├── Chopstick              # Single chopstick with ChopstickProjectile + Collider
│   │   ├── SushiCommon_1-4        # 4 common sushi prefabs with SushiData + Rigidbody
│   │   ├── SushiRare1             # 1 rare sushi prefab
│   │   ├── SushiDanger1-2         # 2 danger sushi prefabs
│   │   └── SushiHitVFX            # Particle burst on chopstick stab
│   ├── Scenes/
│   │   ├── MainMenu               # Title screen with background, buttons, high score
│   │   └── SampleScene            # Main game scene
│   ├── Materials/
│   │   └── GameBG                 # Unlit material for 3D background quad
│   ├── Textures/
│   │   ├── MenuBackground         # Sushi action splash art (main menu)
│   │   ├── GameBackground         # Bamboo forest night scene (game)
│   │   └── ButtonBackground       # Dark wooden board (all buttons)
│   ├── Fonts/
│   │   └── Shotengai              # Custom Japanese-style font applied globally
│   └── Audio/
│       ├── ThrowWhoosh            # Chopstick throw SFX
│       ├── SushiHit               # Stab impact SFX
│       ├── SushiMiss              # Miss/thud SFX
│       ├── ComboDouble            # "Double!" voice line
│       ├── ComboTriple            # "Triple!" voice line
│       ├── ComboQuad              # Fourth combo voice line
│       ├── ComboAmazing           # High combo voice line
│       └── BackgroundMusic        # Looping Japanese arcade music
```

---

## 🧱 Scene Hierarchy

### MainMenu Scene
```
MainMenu
├── Main Camera
├── Directional Light
├── Canvas
│   ├── MenuBackground     ← Full screen UI image (sushi action art)
│   ├── TitleText          ← "Sushi Catcher" in custom font
│   ├── HighScoreText      ← Loaded from PlayerPrefs
│   ├── PlayButton         ← Wooden board background, loads SampleScene
│   └── QuitButton         ← Wooden board background, quits application
├── AudioManager           ← DontDestroyOnLoad, music starts here
└── MainMenuManager
```

### SampleScene
```
SampleScene
├── Main Camera            ← Orthographic, size 8
├── Directional Light
├── GameBackground         ← 3D Quad at Z=10, unlit bamboo forest texture
├── Canvas
│   ├── ScoreText
│   ├── LivesText
│   ├── GameOverPanel
│   │   ├── GameOverTitle
│   │   ├── FinalScoreText
│   │   ├── HighScoreText
│   │   ├── RestartButton
│   │   └── MenuButton
│   ├── ComboPopup
│   └── ComboTimerBar
├── KillZone               ← Invisible trigger at Y=-9
├── SushiSpawner
├── CatchManager
├── ThrowOrigin            ← Fixed launch point at Y=-6
├── GameManager
├── UIManager
├── ComboSystem
└── GameOverManager
```

---

## 🎨 Art & Assets

| Asset | Source |
|---|---|
| Sushi 3D models | GASTRO: Sushi Food Pack FREE by yaro.team (Unity Asset Store) |
| Chopstick 3D model | Ninja Shuriken 25 Pack (Unity Asset Store, free) |
| Bamboo tray prop | Included in GASTRO Sushi pack (`tray_bamboo_small`) |
| Main menu background | Custom AI-generated art (Gemini) |
| Game background | Custom AI-generated art (Gemini) |
| Button background | Custom AI-generated wooden board (Gemini) |
| Font | Shotengai (Japanese arcade style) |
| Audio | freesound.org + pixabay.com/music |

---

## 🛠️ Built With

- **Unity 6** (Universal Render Pipeline)
- **C#**
- **TextMeshPro** for all UI text
- **Unity Physics** (Rigidbody + Colliders) for sushi flight and collision
- **PlayerPrefs** for persistent high score storage
- **Unity Particle System** for hit VFX
- **SceneManager** for scene transitions

---

## 🚀 How to Run

### In Unity Editor
1. Clone or download the project
2. Open in **Unity Hub** -- select Unity 6 LTS
3. Open the `MainMenu` scene from `Assets/Scenes/`
4. Hit **Play** -- the editor script automatically starts from MainMenu

### Build
1. **File > Build Settings**
2. Confirm both scenes are listed (MainMenu index 0, SampleScene index 1)
3. Select your target platform (Windows / Mac)
4. Click **Build and Run**

---

## 📄 License

This project is for personal/portfolio use. Third party assets are subject to their respective Unity Asset Store licenses.
