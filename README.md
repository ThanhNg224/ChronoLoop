# ChronoLoop

**Record a move. Replay it to solve a puzzle.** ChronoLoop is a Unity 2D platformer by Nguyễn Phúc Thành and Vũ Minh Trung. Instead of controlling the character directly during playback, you record a sequence of movement and jumps and let the character follow it.

## How it works

- The [record/playback manager](Assets/Scripts/RecordPlaybackManager.cs) records timed movement and jump actions and plays them back in order.
- The [player controller](Assets/Scripts/PlayerController.cs) handles movement, jumping and respawning. The [button manager](Assets/Scripts/ButtonManager.cs) enables the relevant controls as you switch between recording, stopping and playback.
- The [build scene list](ProjectSettings/EditorBuildSettings.asset) starts at the main menu and includes a tutorial, three levels, and win/lose screens.

## Open and play

1. Install Unity **2022.3.45f1**, matching [the editor pin](ProjectSettings/ProjectVersion.txt).
2. Add the repository root in Unity Hub. Let the locked packages and assets import, then open [MainMenu.unity](Assets/Scenes/MainMenu.unity).
3. Enter Play Mode and start the tutorial. Select **Record**, record left/right movement and an Up Arrow jump, then select **Stop** and **Playback**.
4. Check that the sequence finishes and recording becomes available again. Try retrying a level and returning to the menu.

To make a player build, install the build-support module for your target in Unity Hub, then use **File → Build Settings**.

## Verification

```sh
python3 tools/check_unity_project.py
# Requires the .NET 8 SDK:
dotnet run --project tools/replay-tests/ReplayTests.csproj
```

This [CI check](.github/workflows/project-check.yml) verifies the Editor pin, scene paths and GUIDs, startup scene order, and direct package lock entries without Unity. The replay test also checks recording start, cooldown reset and playback guards using test-only Unity substitutes. These checks do not run Play Mode, import assets in the Editor, or build a platform player.

Artwork and third-party packages retain their original notices. This repository does not assert a new license over imported assets.
