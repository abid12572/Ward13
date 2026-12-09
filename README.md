# Ward 13

A third-person psychological horror game made in **Unity 6 (URP)**. This repository contains **Level 1: City General Hospital**.

You wake up in Patient Room 01 after an accident. You talk to the staff and patients, explore the hospital and find out why nobody talks about Ward 13. At night, something calls the elevator.

## Team

| Member | GitHub | Main work |
|---|---|---|
| Syed Abid Raza | [@abid12572](https://github.com/abid12572) | Project setup, Hospital V2 environment (architecture, furnishing, lighting, signage), core gameplay (third-person movement and camera, interaction, doors, elevator) |
| Areeba | [@areebazeb321](https://github.com/areebazeb321) | User interface: main menu, settings (audio, brightness, mouse sensitivity), keyboard controls, character selection |
| Syed Zill-e-Haider Abbas | [@haider-abbas-dev](https://github.com/haider-abbas-dev) | Characters and animation, NPCs, story and dialogue, Dr. Hale enemy AI, level integration |

## Requirements

- Unity **6000.6.2f1** (Unity 6) with the Universal Render Pipeline
- Windows 10/11

## How to run

1. Clone the repository and open the folder in Unity Hub (**Add → Add project from disk**).
2. Open `Assets/_Ward13/Scenes/MainMenu.unity`.
3. Press **Play**.

For a build, open **File → Build Profiles**. The three scenes are already listed in order: MainMenu, CharacterSelection and Hospital_V2.

## Controls

| Action | Key |
|---|---|
| Move | W / A / S / D |
| Look around | Mouse |
| Sprint | Left Shift |
| Crouch | C |
| Talk / interact | E |
| Pause / close | Esc |

## How the level plays

1. **Main menu**: New Game, Settings (master, music and SFX volume, brightness, mouse sensitivity) and Keyboard Controls.
2. **Character selection**: Haider, Areeba or Abid. Each card spawns that character.
3. **Hospital (day)**: talk to Nurse Sara, Dr. Malik, Mr. Rahim, Ayesha and the guard Kareem. The objective panel and a guide line on the floor show the way.
4. **Night**: the lights drop, and something is calling the elevator.
5. **Elevator**: pressing floor 13 ends the level, which is still under development.

There are a few easter eggs to find.

## Project structure

```
Assets/_Ward13/
  Animations/   Animator controllers and Mixamo clips
  Audio/        Music, story sounds and the audio mixer
  Data/         Dialogue assets and Dr. Hale AI profiles
  Environment/  Hospital V2 art (architecture, furnishing, lighting, signage)
  Materials/    Story and prop materials
  Models/       Rigged characters (players, NPCs, enemies)
  Prefabs/      Player and NPC prefabs
  Resources/    Background music player
  Scenes/       MainMenu, CharacterSelection, Hospital_V2
  Scripts/
    AI/         Dr. Hale enemy AI (state machine, perception, stealth), for later levels
    Characters/ Character animation and foot IK
    Editor/     "Ward 13" menu tools that build the level
    GameFlow/   Menus, character selection, spawning, settings
    Horror/     Screen fader and threat feedback
    Interaction/ Interaction system, doors and elevator
    Player/     Third-person movement and camera
    Story/      NPCs, dialogue, objectives, night and ending
  Settings/     Rendering profiles (brightness, night look)
  UI/           Menu backgrounds, portraits and fonts
Docs/           Character design, hospital layout and the asset licence record
```

The **Ward 13** menu in the Unity editor holds the tools used to build the game:

| Menu item | What it does |
|---|---|
| 1. Prepare Animation Clips | Prepares the animation clips |
| 2. Import Rigged Characters | Imports the rigged characters |
| 3. Build Player Animator Controller | Builds the player animator controller |
| 4. Build Player Prefabs | Builds the player prefabs |
| 5. Build Hospital Level | Places the NPCs, story, guide line and easter eggs |
| 6. Build Menu Music + Character Portraits | Builds the menu music and character portraits |

## Credits

- Hospital art: see [Docs/Environment/THIRD_PARTY_ASSETS.md](Docs/Environment/THIRD_PARTY_ASSETS.md) for every source and licence (MadDuck Modular 3D Hospital Environment, vinish.dev, Innerscene and kernelCAD).
- Animations: Mixamo.
- Font: Cinzel (SIL Open Font License).

Some hospital assets may only be shared within the development team, so keep this repository **private** and share it by adding collaborators.
