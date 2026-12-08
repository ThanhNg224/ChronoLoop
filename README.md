# ChronoLoop

A 2D puzzle platformer by Nguyễn Phúc Thành and Vũ Minh Trung. Record a sequence
of movement and jumps, then replay it to solve the level.

## Open and play

1. Install the Editor version pinned in
   [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt): Unity **2022.3.45f1**.
2. Add this repository's root folder as a project in Unity Hub and let the
   locked packages and assets import. Open `Assets/Scenes/MainMenu.unity`.
3. Enter Play Mode and start the tutorial. Use the on-screen Record, Stop and
   Playback buttons. Record left/right movement and an Up Arrow jump, stop,
   then play the sequence back. Check that the sequence finishes and recording
   becomes available again. Try retrying a level and returning to the menu.
4. To build a player, install its build-support module in Unity Hub, then use
   **File → Build Settings**. The project opens at MainMenu and includes the
   Tutorial, three levels, Lose and WIn scenes.

## Verify the checkout

```sh
python3 tools/check_unity_project.py
```

The check validates the editor pin, build scene paths/GUIDs, startup scene
ordering and direct package lock entries. It runs in GitHub Actions without
Unity. Play Mode, Editor import and platform builds require the Editor and are
not verified by this workflow.

Artwork and third-party packages are kept with their original notices. This
repository does not assert a new license over the imported assets.
