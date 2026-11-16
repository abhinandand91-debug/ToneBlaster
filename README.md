<!-- showcase-header -->
<div align="center">

<h1>ToneBlaster</h1>

<p><b>A voice-controlled artillery duel: hum a musical note to aim, hold it to fire.</b></p>

<img src="https://img.shields.io/badge/Unity-2022.3-000000?style=flat-square&logo=unity&logoColor=white" alt="Unity: 2022.3"> <img src="https://img.shields.io/badge/input-microphone%20pitch-8250df?style=flat-square" alt="input: microphone pitch"> <img src="https://img.shields.io/badge/status-prototype-6e7781?style=flat-square" alt="status: prototype">

<p><a href="https://abhinandand91-debug.github.io/">Portfolio</a></p>

<p><img src="docs/media/shot-1.jpg" width="720" alt="Arena"></p>
<sub>The arena, captured from the game running in Unity.</sub>

</div>

---

<!-- /showcase-header -->
## How it plays
Two tanks take turns on one battlefield. Instead of a stick or buttons, you **sing or hum**: the microphone's pitch is detected
and mapped to a musical note, and each valid note aims the gun at a specific ground zone. Hold the note long enough and the
tank fires. Damage depends on how precisely the shell lands.

## What is in the prototype
- **Pitch detection** from the microphone (`Audio/PitchDetector`, `MicInputReader`) mapped to notes (`VoiceNoteMapper`, `NoteMapConfig`).
- **Hold to fire:** a note must be held for a configurable time before a shot (`NoteHoldConfig`).
- **Artillery:** projectile launcher with a trajectory preview, pooled projectiles, explosion damage and health bars.
- **Turns:** a turn manager alternates the two tanks.
- **Keyboard mode** for testing without a microphone: keys 1 to 9 pick a note.

## Open and play
1. Open the `ToneBlaster` folder in Unity Hub with **2022.3.62f3**.
2. Open `Assets/Scenes/Main.unity` and press Play. Allow microphone access, or use the keyboard keys 1 to 9.
