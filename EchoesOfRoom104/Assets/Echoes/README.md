# Echoes of Room 104

A 2D point-and-click psychological mystery made with Unity.

Mira wakes up in Room 104 of a roadside motel and remembers nothing. To get out, she has to explore the motel, collect and combine items, solve puzzles and piece together what happened on the night of October 12. The full story and the walkthrough are in **STORY.md**.

A first playthrough takes about **20 minutes**.

## How to run

1. Open the project in Unity 6 (any 2D or 3D template).
2. In the top menu, choose **Echoes of Room 104 → Build Full Project**. This builds all scenes, the UI prefab and the item assets.
3. Open `Assets/Echoes/Scenes/MainMenu.unity` and press **Play**.

## Controls

| Action | Mouse | Touch |
|---|---|---|
| Inspect an object or go through a door | Left click | Tap |
| Skip the text animation | Click while text is typing | Tap |
| Inspect an item | Click it in the inventory | Tap |
| Use an item | Drag it from the inventory onto an object | Drag |
| Combine items | Drag one item onto another | Drag |
| Pause / settings | **MENU** button, top right | Tap |

## Features

- **7 scenes:** Main Menu, Room 104, Bathroom, Corridor, Lobby, Memory (night road), Hospital.
- **One continuous story** told through object descriptions, the phone, the guestbook, a video tape and memories.
- **6 kinds of puzzles:** pickup, use item, combine items, code lock, click-in-order sequence, and backtracking between scenes.
- **Rooms change with the story** (`FlagVisibility`): Room 104 gets darker, then turns red and reveals the code digits.
- **Responsive input:** hover highlight, a name hint next to the cursor, a custom cursor, pixel-precise hitboxes (`PolygonCollider2D`), skippable typewriter text, mouse and touch.
- **Saves:** current scene, inventory and story flags, stored as JSON in `PlayerPrefs`. **Continue** brings you back to the last scene.
- **Settings:** music volume, SFX volume and fullscreen, saved between sessions.
- **Animator:** lamp, corridor light and heart monitor glows use one Animator Controller (On ↔ Flicker, switched by a trigger).
- **Particle System:** dust in the lamp light, rain on the night road.
- **Adaptive UI and camera:** `CanvasScaler` (Scale With Screen Size) and `CameraFitter`.

## Project structure

```
Assets/Echoes
├── Art/            sprites, one folder per scene, plus Items and Common
├── Animations/     Glow.controller and 2 clips (created by the builder)
├── Data/Items/     ItemData assets (ScriptableObjects)
├── Editor/         EchoesBuilder (scenes + story), UIBuilder (UI), EditorTools
├── Materials/      particle material
├── Prefabs/        GameUI.prefab (the UI in every game scene)
├── Resources/      Audio, Cursors, ItemDatabase
├── Scenes/         MainMenu, Room104, Bathroom, Corridor, Lobby, Memory, Hospital
└── Scripts/
    ├── Core/       GameState (save), GameSettings, AudioManager, input, cursor, camera
    ├── Gameplay/   Hotspot, FlagVisibility, SequencePuzzle, PlayerInput, items, SceneInfo
    └── UI/         GameUI, DialogueBox, InventoryBar, Keypad, menus, fader
```

## Architecture in short

- **`Hotspot`** is the one component every clickable object uses. Its action (Inspect / Pickup / UseItem / CodeLock / Finish), required item, code, reward, story flag and target scene are all set in the Inspector.
- **`GameState`** stores the scene, the items and the **flags**. A flag is a string such as `got_hairpin` or `portrait_open` that marks something that already happened. Every change is saved and fires a `Changed` event.
- **`FlagVisibility`** shows or hides objects based on flags.
- **`GameUI`** is the UI prefab placed in each game scene. Other scripts use it to show text, open the keypad and change scenes.
- **`PlayerInput`** handles hover, clicks and drag-and-drop.

## Art and audio

The art is placeholder art made with AI assistance, styled after Fran Bow: frontal rooms, faded wallpaper, black-and-white tiled floors, a round vignette, and black-and-white memory scenes with only red left in colour. The music and sounds are generated procedurally.
