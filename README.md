# Halloween

A small Halloween-themed 2D game made with Unity 6 (6000.0.26f1).

Witch's cauldrons (`Hexenkessel`) fall from the sky at random positions. A spawner creates a new one every few seconds within a configurable horizontal range.

## Project structure

| Path | Content |
|---|---|
| `Assets/Scripts/Spawn.cs` | Spawner that drops a prefab at a random X position on a fixed interval |
| `Assets/Prefabs/Hexenkessel.prefab` | Falling cauldron object |
| `Assets/Scenes/SampleScene.unity` | Main scene |
| `Assets/Sprites/` | Game sprites |

## Run

1. Install Unity 6000.0.26f1 via Unity Hub.
2. Add this folder in Unity Hub and open it.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Tech
Unity 6 · C# · Universal Render Pipeline (2D)
