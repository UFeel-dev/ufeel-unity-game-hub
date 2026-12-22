# Scene Reference

> [<- Game Hub](README.md)

Scenes live in `Assets/Hub/Scenes` and `Assets/Games/<Category>/<Game>/Scenes`. Every scene below is in the build settings.

## Game Hub (`GameHub`)

**Role:** Lobby used to reach every game.

- First-person controller with mouse look.
- Door carousel. The room menu has one sub-menu per category, driven by the mouse, the arrow keys, the door number, the eyes or a hand.
- The picked door comes down halfway and a staircase rises to it. Climb it and press **E**. Picking another door lowers the staircase first.
- Doors whose game is not ready show "In progress" and stay closed.

**Main scripts:** `CarouselRotator`, `DoorSelectionManager`, `DoorPicker`, `DoorTrigger`, `SceneLoader`

## Emotion-Based Games

### Maze

**Role:** Emotion-driven labyrinth.

**Main script:** `MazeManager`

**See also:** [Maze README](../Emotions/Maze/README.md)

### Animals

**Role:** Emotion-based memory game.

**Main script:** `AnimalsManager`

**See also:** [Animals README](../Emotions/Animals/README.md)

## Eye-Tracking Games

### Car

**Role:** Vehicle driven with the eyes.

**Main script:** `VehicleController`

**See also:** [Car README](../EyeTracking/Car/README.md)

## Hand-Tracking Games

### Fireflies

**Role:** Arcade game played with one or two hands.

**Main scripts:** `FirefliesHost`, `FirefliesGame` (`Assets/Shared/Fireflies`)

**See also:** [Fireflies README](../HandTracking/Fireflies/README.md)

## Body-Tracking Games

### Semaphore

**Role:** Arcade game played with both arms.

**Main scripts:** `SemaphoreHost`, `SemaphoreGame` (`Assets/Shared/Semaphore`)

**See also:** [Semaphore README](../BodyTracking/Semaphore/README.md)

## Speech-To-Text Games

### Escape Room

**Role:** Voice-controlled escape room (French or English commands).

**Main script:** `SpeechManager`

**See also:** [Escape Room README](../SpeechToText/EscapeRoom/README.md)

## Heart Rate Games

### Rhythm Game

**Role:** Four-lane rhythm game whose difficulty follows the heart rate.

**Main script:** `RhythmGameManager`

**See also:** [Rhythm Game README](../HeartRate/RhythmGame/README.md)

## Mixed-Feature Games

### Survivor

**Role:** 2D top-down survival game with spells cast by voice.

**Main scripts:** `SurvivorHost`, `SurvivorGameManager` (`Assets/Shared/Survivor`)

**See also:** [Survivor README](../Mixed/Survivor/README.md)

### Hush

**Role:** First-person horror demo. Monsters, lights and music follow the heart rate, stress and face.

**Main scripts:** `HorrorHost`, `HushPlay` (`Assets/Shared/Horror`)

**See also:** [Hush README](../Mixed/Horror/README.md)
