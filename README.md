# Machine Safety Check

Unity 6.7 LTS (6000.7.0f1) · XR Interaction Toolkit 3.7.0

## How to play

Open the project in Unity Hub, then open Assets/Scenes/machine scene.unity and press Play. On Windows, unzip the whole build folder and run the .exe from that folder.

1. Put on the yellow helmet in XR. The game switches to mouse controls as soon as the helmet is on.
2. Drag the workpiece from the table into the clamp. It snaps into place when you let go.
3. Click the guard to close it. Hold the left mouse button on the valve until it turns 180°.
4. Press Start to see your time, mistakes and score. Each mistake costs 10 points. You need a clean run to pass.

Drag the background to orbit. Try Start early for a warning. Press R on desktop to restart in XR.

## Trying the helmet in XR

The trainer starts in XR. Choose the left hand with T or the right hand with Y. Move the mouse to guide the hand and scroll to reach forward or pull back. Hold G to grab the helmet. Bring it close to your head and release G. If you release too far away, the helmet returns to the table.

## Scripts

- `SafetyTrainer.cs` — Reads procedure.json, checks the order of the steps and keeps score.
- `TrainerInput.cs` — Handles clicks, dragging, camera movement and reset.
- `TrainerItem.cs` — Stores where each object starts and where it should go.
- `ValveSpinner.cs` — Tracks how far the valve has turned and stops it at the target angle.
- `TrainerUI.cs` — Shows the current step, timer, warnings, progress and final result.
- `TrainerAudio.cs` — Plays sounds for clicks, mistakes, completed steps and the end of the task.
- `TrainerModeSwitch.cs` — Uses XR for the helmet step and desktop controls for the rest.
- `XRHelmetEquip.cs` — Equips the helmet when you release it within 42 cm of the headset.
- `CreateHelmetDemo.cs` — Creates the separate helmet demo scene in the Unity Editor.

## Valve fixes

The wheel turned too slowly because the original script applied delta time twice. It now uses it once and counts degrees turned from the starting angle. Letting go stops the wheel, reaching the target completes the step once, and reset returns the wheel to its original position.

## Profiler

In frame 2631, Unity spent 6.06 ms on incremental garbage collection while waiting to display the next frame. The recording does not show which script created those allocations.

The timer text now updates once a second. The step and score text only update when the trainer state changes.

[<img src="Docs/Profiler.png" alt="Unity Profiler frame 2631" width="460">](Docs/Profiler.png)

## Limitations and VR plans

Only the helmet works in XR. The demo was tested in the Unity Editor with the simulator. Windows and headset tests are still pending.

- Map the controller buttons to the existing grab, hold and release actions using OpenXR.
- Let players grab the workpiece, snap it into the clamp and turn the valve by hand.
- Put the instructions beside the machine and let players point at Start and Reset.

On a standalone headset, I would check how much frame time shadows take and how much memory the textures use. I would try shorter shadow distances and smaller textures on the helmet and valve.
