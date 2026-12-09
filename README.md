# Паранормальное расследование 3D

## Godot port (branch godot-port)
This branch adds an early Godot 4 prototype while preserving the original Unity project files.

Included so far:
- First-person 3D test scene, keyboard movement and mouse look.
- Flashlight and ray-based interaction hook.
- Random ghost case selection.
- Basic ghost patrol/chase prototype.
- Evidence notebook data model.
- ENet host/join foundation for up to four peers.

This is not yet a complete game and no Android APK has been built or verified. The Godot version still needs a proper house map, mobile touch controls, full notebook UI, working evidence devices, synchronized multiplayer gameplay, Android export configuration and testing.

Open the Godot project with Godot 4.x by importing this folder and running Scenes/Main.tscn.

## Original Unity version
The Unity project remains in this branch too; it has not been deleted. The stable original Unity development line is the main branch.

The Unity prototype previously included a generated abandoned-house scene, first-person controller, flashlight, pickups, mobile HUD, ghost patrol/chase, and evidence notebook. Its Android workflow requires a Unity license configured in GitHub Actions.

## Project direction
Target platform: Android, landscape orientation, first-person 3D paranormal investigation. Planned gameplay: random ghost type and clues per mission, evidence equipment, a notebook for identifying the ghost, and online co-op.

The co-op architecture is started with ENet, but host/join alone is not finished multiplayer. Player movement, ghost authority, clue state, doors and item ownership still need network synchronization and testing.
