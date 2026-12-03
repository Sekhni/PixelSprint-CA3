# Pixel Sprint
One-thumb endless runner. Unity 6.6, Android (sideload), URP, IL2CPP, ARM64.

Swipe left or right to switch lanes past dumpsters, up to jump low railings, down to slide under raised beams. The run speeds up from 9 to 16 m/s; reach 600 m to clear the sprint. Coins from dodging buy a faster lane switch.

## Controls
- Swipe left / right: switch lane (Editor: arrow keys or A/D, or drag with the mouse)
- Swipe up: jump over the orange hurdle (Editor: up arrow or W)
- Swipe down: slide under the purple bar; in the air it drops you fast (Editor: down arrow or S)
- Pause button (top-right) or Android back: pause / resume
- Android back in menus: close the current panel; on the main menu it sends the app to the background
- Settings: vibration, reduce motion, performance overlay, text size, About / Build Info (title, version, build date, device)

## Project layout
- Scenes: Boot (persistent App object, loading screen, settings), Menu, Game, Result. Boot is first in the build list.
- `Assets/Scripts`: Core (bootstrap, scene loader, lifecycle, back button), Input, UI, Gameplay (state machine, pooled road chunks), Economy, Telemetry, Performance.
- `Pixel Sprint > Build Everything` (Editor menu) regenerates the scenes, chunk prefabs, quality levels and Android player settings.

## Signing
- Keystore: pixelsprint-release.keystore, stored outside the repo (not committed)
- Alias: pixelsprint
- Validity: 4 Oct 2026 to 21 Sep 2076
- SHA-256: 93:E3:84:C7:0B:ED:68:D5:06:B1:BB:88:FA:E6:AD:91:5D:69:88:3F:BD:DD:5A:30:4F:21:61:79:09:6B:21:C2
- Passwords are kept in a password manager, never in the repo
- A second backup copy of the keystore is kept in a separate location
- keytool reports the certificate as SHA1withRSA (weak). This is fine for sideloading.
- *.keystore and *.jks are in .gitignore

## Build
1. Clone the repo and open it in Unity 6.6 with Android Build Support.
2. File > Build Profiles > Android > Switch Platform.
3. Run Pixel Sprint > Build Everything once (creates the Boot/Menu/Game/Result scenes, road-piece prefabs and Low/Mid/High quality levels).
4. Player Settings (also in the Android Release build profile): IL2CPP, ARM64 only, Portrait, package name com.ahmedsekhni.pixelsprint, Version 1.0.0, Bundle Version Code 4.
5. Publishing Settings: Custom Keystore with your own keystore and alias. Build App Bundle off.
6. Use the release profile (Development Build off) and build to Builds/Final/PixelSprint-1.0.0-arm64.apk.
7. Install: adb install -r Builds/Final/PixelSprint-1.0.0-arm64.apk
8. For FT frame-time and GC numbers, make a separate Development Build (the sampler is off in release). Do not submit that one.

## Device targets
- Minimum API 26, target API 36
- Tested: Samsung Galaxy S22 (SM-S901B), Android 16, Vulkan, 1080x2340
- Play target API policy: https://support.google.com/googleplay/android-developer/answer/11926878

## Quality tiers
Low / Mid / High quality levels (URP-Low/Mid/High). DeviceTier picks one from RAM and CPU cores at start-up. Low runs at 30 fps, Mid and High at 60.

Thermal scaling: ThermalScaler lowers the render scale to 0.85 when Adaptive Performance warns that throttling is close, and to 0.7 with a 30 fps cap while throttling. If AP is not active it uses frame time instead. Gameplay never changes, only picture quality.

## Known issues
See [KnownIssues.md](KnownIssues.md).

## Releases
- CA3 final: Builds/Final/PixelSprint-1.0.0-arm64.apk (v1.0.0, code 4), tag v1.0-CA3. Builds/ is in .gitignore; the APK and videos are attached to the GitHub Release.
- CA2: releases/PixelSprint-0.9.0-arm64.apk (v0.9.0), tag v0.2-CA2. Kept as the "before" build for the performance comparison.

## Folder layout (CA3)
- `Builds/Final/`: final APK and final-playthrough.mp4 (not in git)
- `docs/QA/`: test-plan.md, performance.md, bugs.md, survey.md, release-checklist.md, submission-checklist.md
- `docs/CA3/`: resume tests, Perfetto and AGI evidence, raw survey CSV
- `docs/Journal/`: Reflective_Journal_CA3.md
- `docs/Slides/`: slides PDF and the video plan
- `docs/privacy-statement.md`
- `docs/CA2/`: CA2 evidence, unchanged

(Windows treats `Docs` and `docs` as the same folder, so the brief's `/Docs/` is `docs/` here.)

## Credits
- Runner: "LowPoly Robot" by Quaternius (quaternius.itch.io/lowpoly-robot), CC0. Licence in Assets/Art/Models/Quaternius/License.txt.
- Dumpster, construction barrier and street lamp: "City Kit (Roads)" by Kenney (www.kenney.nl), CC0. Licence in Assets/Art/Models/Kenney/License.txt.
- Sound effects: generated for this project (see AI assistance).

## Repository
https://github.com/Sekhni/PixelSprint-CA3 (CA3). CA2 is at https://github.com/AhmedSekhni/PixelSprint-CA2 (pushed there while my Sekhni account was locked behind 2FA).
