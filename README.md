# Driving Madness

Unity project from the October 2020 snapshot of Driving Madness.

## Play in the editor

1. Install Unity **2019.4.11f1** through Unity Hub or the [Unity download archive](https://unity.com/releases/editor/archive). Install Blender and associate it with `.blend` files so Unity can import the models.
2. Add the repository root in Unity Hub and open it. Allow time for Unity to restore packages and import the assets.
3. Open [Level1](Assets/Scenes/Level1.unity) and press **Play**.

The car controller uses Unity's Horizontal and Vertical input axes. See [SimpleCarController.cs](Assets/Scripts/SimpleCarController.cs) for the steering and wheel logic.

## Project layout

- [Assets/Scripts](Assets/Scripts) contains gameplay, menus and save logic.
- [Assets/Scenes](Assets/Scenes) includes extra levels beyond the 17 enabled in [Build Settings](ProjectSettings/EditorBuildSettings.asset). Keep the scene order when building because level progression uses build indices.
- [Packages](Packages) records Unity dependencies and [ProjectSettings](ProjectSettings) contains the editor and build configuration.

Generated Unity caches and local IDE settings are omitted. The original Unity cloud project and organization IDs have been cleared.

Third-party assets remain subject to their respective licenses. See the included asset documentation for credits and terms.
