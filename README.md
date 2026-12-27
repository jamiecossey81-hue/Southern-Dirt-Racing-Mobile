# Southern Dirt Racing Mobile — Unity 6 foundation

This is a Unity 6 URP-ready starter project structure. It creates a playable greybox dirt oval and a simple rear-wheel-drive dirt car at runtime. It is not a finished simulator, photorealistic asset pack, or Android APK.

## Open in Unity
1. Install Unity 6 with Android Build Support (Android SDK & NDK tools and OpenJDK) on a supported desktop computer.
2. Open this folder in Unity Hub. Unity will resolve packages from `Packages/manifest.json`.
3. Create a scene named `Assets/Scenes/Main.unity` (or use the included runtime bootstrap in an empty scene).
4. Add `Assets/Scripts/RacingBootstrap.cs` to an empty GameObject named `RacingBootstrap`.
5. Press Play. The bootstrap creates the oval, car, camera, and UI at runtime.

## Phone-only note
GitHub Codespaces can edit these files in a browser, but it cannot run the full Unity Editor or build a normal Android APK. A Unity build still requires a supported build machine. Keep the project source in GitHub and use a free build machine only if one is available under its usage terms.

## Controls
- Keyboard: W/Up throttle, S/Down brake/reverse, A/D steer, Space handbrake.
- Touch: on-screen throttle, brake/reverse, and steering buttons appear at runtime.

## Current systems
- Runtime-generated oval track, walls, lights and basic dirt surface.
- Rear-wheel-drive vehicle with wheel colliders, torque curve, steering, braking, downforce and basic traction tuning.
- Chase camera and simple HUD/touch input.

## Next production steps
Replace primitive geometry with licensed or original sculpted class-specific meshes and PBR textures; create scanned/surveyed track meshes from authorized references; add suspension tuning, tire model validation, damage, AI racecraft, career progression, audio, and device profiling.
