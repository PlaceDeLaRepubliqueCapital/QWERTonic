> ## ⚠️ Notice: Development Has Moved to [QWERTonic-Native](https://github.com/PlaceDeLaRepubliqueCapital/QWERTonic-Native)
>
> **This original Unity version of QWERTonic is no longer being updated.**
> All new development, performance improvements, instruments, and releases now live in our standalone C++ repository:
>
> - **New Repository:** [github.com/PlaceDeLaRepubliqueCapital/QWERTonic-Native](https://github.com/PlaceDeLaRepubliqueCapital/QWERTonic-Native)
> - **Latest Download (Releases):** [QWERTonic-Native Releases](https://github.com/PlaceDeLaRepubliqueCapital/QWERTonic-Native/releases/latest)
> - **Official Page:** [republique.capital/qwertonic](https://republique.capital/qwertonic)
>
> ### Why We Replaced Unity with QWERTonic Native
>
> As a live keyboard musical instrument, responsiveness and timing evenness matter more than anything else. While building and testing the Unity version, we hit fundamental limits in Unity's game-engine architecture:
>
> 1. **Lower Latency & Even Arpeggios:** Unity's audio pipeline and frame loop added extra buffering (512–1024 samples) and uneven note-start timing during fast runs and arpeggios. **QWERTonic Native** is rebuilt from the ground up in pure **C++17 + `miniaudio`**, talking directly to **CoreAudio** on macOS at a **64-frame (1.33 ms) buffer** with sub-buffer timestamp placement, 0.5 ms native key polling, and zero garbage-collection pauses (with a cross-platform C++ core ready for Windows WASAPI).
> 2. **Instant Launch & Tiny Footprint:** Dropping the 3D game engine cuts the native executable to under 1 MB, makes startup nearly instantaneous, and dramatically lowers CPU and battery usage.
> 3. **Full Sound Quality & Performing Fidelity:** Every core performing detail from the original version is preserved—46 keys per instrument, Left Shift & Caps Lock layer lock, Space sustain pedal, 70 ms linear release fade-out, and bit-identical default Concert Hall reverb + 0.20 distortion—with all samples preloaded uncompressed at 48 kHz.
>
> ### What's New in QWERTonic Native
>
> - **Three Instruments:** Acoustic Guitar (+ Harmonics), Harpsichord (+ Upper Octave), and **Studio Grand Piano** (48 kHz 24-bit, with **Reverse Piano** on Left Shift / Caps Lock).
> - **Live Trackpad FX Controller:** Two-finger vertical slide for Reverb (0–100%), two-finger horizontal slide for Distortion/Overdrive (0.00–1.00, scaling up into electric-guitar and synth territory), pinch for Room Decay (0.2–14.0 s), two-finger double-tap to reset, and `Delete` to toggle FX on/off.
> - **Notation + Rhythm + Auto-Play:** All 5 built-in pieces (*Passacaglia*, *Vivaldi: Winter*, *Beethoven Virus*, *Bella Ciao*, and the full *Bach Cello Suite No. 1 Prelude*) with barlines, proportional rhythm notation, Wait Mode, Rhythm Mode (live BPM & metronome), and Auto-Play.
>
> *This repository remains public for reference and legacy Unity v1 builds (such as the older Windows 1203 and Unity macOS builds). For the best performing experience, please use **[QWERTonic-Native](https://github.com/PlaceDeLaRepubliqueCapital/QWERTonic-Native)**.*

---

[QWERTonic](https://github.com/PlaceDeLaRepubliqueCapital/QWERTonic) is a virtual music instrument software that allows you to perform music 🎹🎼 with your computer keyboard⌨️.

Guitar🎸 and harpsichord🎹 are so far supported.

A Place de la République Capital Product:
<img width="470" alt="QWERTonic Logo" src="https://github.com/user-attachments/assets/17a6fbde-ef68-46c8-9c83-55258a79e09e">

<img width="1440" alt="Screenshot 2024-11-24 at 2 51 09 AM" src="https://github.com/user-attachments/assets/d1b0ab17-3722-4c89-b3c4-435d3caab7a8">

Aime-moi moins, aime-moi longtemps!

We hodl assets, trade risks, and sponsor artists.
