# Maze

> [<- Back to README](../../../README.md)

![Maze](../../Assets/maze.png)

Find the way out of a maze whose doors open to emotions.

- The closest door is outlined, with the emotion it asks for. Hold that emotion for about two seconds and the fog clears.
- Some doors close behind you, and some only open from one side.
- A **Hint** room shows the way out, a **Bonus** room reveals the map around it, and a **Trap** room sends you back to the start.
- The minimap fills in as you explore.

Clearing a level unlocks the next one. After the last level comes **Unlimited**, an endless series of growing mazes. Every maze is generated again each time.

Press **L** twice to go back to the level select.

## Levels

The levels are assets in `Assets/Games/Emotions/Maze/Levels`.

- `MazeCatalog` lists the levels in order, the emotions with their door color, and the Unlimited settings. `MazeManager` reads it.
- `MazeLevelDefinition` (**Create > GameHub > Maze > Level**) sets the size of the grid, the emotions, the share of loops, closing doors and one-way doors, the number of special rooms, and the room shapes.

Progress is saved in `PlayerPrefs`. Reset it from the level select, or with **Reset saved progress** in the context menu of `MazeCatalog`.

## Sounds

The sounds are generated and saved in `Assets/Games/Emotions/Maze/Audio`. After changing `MazeSynth` (`Assets/Shared/Common/Synth`), run **Tools > Maze > Bake Sounds**.
