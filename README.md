# STREET BOSS™: EXTREME DRIVING — Unity project scaffold

This is a starter scaffold around the C# scripts supplied in the original ZIP.
It is NOT yet a complete or playable game.

## Intended editor
Unity 2022.3 LTS with Android Build Support (SDK, NDK and OpenJDK).

## First setup in Unity
1. Open this folder as a Unity project in Unity 2022.3 LTS.
2. Wait for package import and script compilation.
3. From the Unity menu choose: STREET BOSS > Generate Starter Scene.
4. Open Assets/Scenes/StreetBoss_Prototype.unity.
5. Check the Console for compile errors before proceeding.

The generated scene contains only temporary primitive placeholders. It does not
include production car models, city assets, finished UI, sound, or configured
gameplay prefabs. The existing scripts may need integration and fixes before
they work together.

## Project folders
- Assets/Scripts: supplied game code
- Assets/Editor: editor-only starter scene generator
- Assets/Scenes: generated prototype scene
- Assets/Art, Audio, Prefabs, UI: locations for future game assets
- Packages/manifest.json: Unity package manifest
- ProjectSettings/ProjectVersion.txt: intended Unity editor version

Do not commit Unity-generated Library, Temp, Obj, Logs, or UserSettings folders.
Keep Assets .meta files once Unity generates them.
