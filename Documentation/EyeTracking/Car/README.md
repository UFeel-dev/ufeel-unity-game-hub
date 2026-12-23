# Car

> [<- Scene Reference](../../GameHub/Scenes.md)

![Car](../../Assets/car.png)

## Role

Vehicle navigation using eye tracking.

## Gameplay

- Walk into the vehicle to get in.
- The car drives forward and turns when you look far left or far right. Looking around the middle of the screen keeps it straight. A ring shows where you look.
- Look below the yellow line at the bottom of the screen to brake, and keep looking there to reverse.
- Blink twice to stop the car, and twice again to drive.
- **G** switches to the direction mode. Look up or down for a moment to shift between **Drive**, **Stop** and **Reverse**, left or right to steer.
- **R** puts the car back on its wheels when it ends up on its side or upside down.
- The indicator at the bottom right shows the gear and the steering.
- Crossing the finish line returns to the hub.

## Objective

Drive the vehicle to the finish line using eye tracking.

## Main Script

`VehicleController`

## Keyboard shortcuts

| Key | Action |
| --- | --- |
| **W** (**Z** on AZERTY) / **S** | Accelerate / reverse while held, fallback for the gears |
| **A** (**Q** on AZERTY) / **D** | Steer, fallback for the eyes |
| **G** | Switch between screen position and direction driving |
| **R** | Put an overturned car back on its wheels |

Keys can be rebound in **Pause > Settings > Controls > Key bindings**.
