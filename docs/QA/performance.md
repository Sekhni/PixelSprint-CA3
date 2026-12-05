# Performance: Pixel Sprint 1.0.0

Every number here was measured on the phone. A blank means not measured yet.
Method: Development Build of the same code, Unity Console attached to the phone over USB
(Console > player dropdown > Samsung SM-S901B), reading the `FT` line that `FrameTimeSampler`
prints every 600 frames (about 10 s). Raw log: [docs/CA3/perf/ft-log-2026-12-05.md](../CA3/perf/ft-log-2026-12-05.md).

## Devices tested
| | Device 1 | Device 2 |
|---|---|---|
| Model / Android | Samsung Galaxy S22 (SM-S901B) / Android 16, API 36 | |
| GPU / RAM / screen | Samsung Xclipse 920 (Vulkan) / 7271 MB / 1080x2340, 60 Hz | |
| Tier picked by DeviceTier | Mid (60 fps target) | |
| versionName / versionCode | 1.0.0 / 4 | |
| About screen | Pixel Sprint, 1.0.0, built 5 Dec 2026 04:53, device shown ([screenshot](../CA3/qa/about-screen-s22.png)) | |
| Cold start TotalTime ms | | |

APK size (final release, `Builds/Final/PixelSprint-1.0.0-arm64.apk`, built 5 Dec 06:20): 35.9 MB (37,637,221 bytes)

## Frame time (S22, 5 Dec 2026)
Target 16.7 ms (60 fps). Each row is the mean of the 10-second windows in that state.

| State | Windows | avg ms | p99 ms |
|---|---|---|---|
| Menu, idle | 5 | 16.68 | 16.74 – 16.81 |
| Gameplay, full run 0 – 600 m (incl. top speed 16 m/s) | 4 | 16.68 | 16.78 – 16.83 |
| Gameplay after the GC fix | 3 | 16.68 | 16.75 – 16.76 |

Frame pacing is locked to the 60 Hz display: avg 16.68 ms in every window, and the worst 1% of frames
is within 0.15 ms of the average. No frame in any window went over the 16.7 ms budget by more than 0.2 ms.

## Memory and GC (Development Build, FT line)
| Measure | Value |
|---|---|
| System used memory | 243 – 348 MB (343 – 348 MB after several runs, 243 – 244 MB on a fresh start) |
| Managed heap in use | 3.3 – 3.9 MB |
| GC allocated per frame, menu idle | 4 B/frame |
| GC allocated per frame, gameplay **before** fix | 29 – 52 B/frame (mean 39.8) |
| GC allocated per frame, gameplay **after** fix | 4 – 5 B/frame (mean 4.3) |
| Garbage collections during steady play | 0 per 10 s, before and after |
| Collections around scene loads | 1 – 2 per load (Menu/Game/Result) |

Scene loads on the S22: Game 98 ms, Result 42 – 64 ms, Menu 42 – 44 ms.

## Before and after (Week 11 Lab B)
| Fix | Before | After | Build |
|---|---|---|---|
| 1. Coin pop and crash flash rewritten from `async Awaitable` + `NextFrameAsync(token)` to timers in `Update` (FeedbackFx.cs) | gameplay GC 39.8 B/frame (29 – 52), p99 16.78 – 16.83 ms | gameplay GC 4.3 B/frame (4 – 5), p99 16.75 – 16.76 ms | 1.0.0 (4), Development Build, S22 |

"GC 39.8 B/frame before, 4.3 B/frame after, build 4, same phone, same full 600 m run."
Why it allocated: each `NextFrameAsync(token)` registers a callback on the cancellation token every frame,
and every dodge made a new linked `CancellationTokenSource`. The effect ran for 0.5 s after each of the
roughly one dodge per second, so it was allocating for about half of all gameplay frames.
Frame time was already at the 60 fps cap, so the gain is in garbage, not in milliseconds: less garbage
means fewer collections over a long session.

## Thermals
Soak on 5 Dec 2026 (about 06:24 – 06:31), S22 unplugged, brightness about 50%, Settings > Performance overlay on,
continuous runs. Screenshots in play order (coin total goes 1650 -> 1671 -> 1810); the exact minute of each
screenshot was not recorded, so they are not labelled 0 / 5 / 10 min.

| Screenshot | Overlay | Tier / render scale |
|---|---|---|
| [1: in a run at 245 m](../CA3/perf/soak-1-run-245m.png) | 16.7 ms, 60 fps, AP inactive | Mid / 1.00 |
| [2: result after 209 m](../CA3/perf/soak-2-result-209m.png) | 16.7 ms, 60 fps, AP inactive | Mid / 1.00 |
| [3: result after 149 m](../CA3/perf/soak-3-result-149m.png) | 16.7 ms, 60 fps, AP inactive | Mid / 1.00 |

Result: the phone was not warm to the touch at the end. Frame time stayed at 16.7 ms (60 fps) and the
render scale stayed at 1.00, so `ThermalScaler` never needed to step down. "temp -1.00" means the phone does
not give Adaptive Performance a temperature reading ("AP inactive"), which is why the scaler has its own
frame-time fallback. Battery temperature in degrees was not measured (that needs adb `dumpsys battery`).

How the game would degrade: `ThermalScaler` lowers render scale to 0.85, then to 0.7 with a 30 fps cap,
after 6 s of frames 20% over budget (or on an AP throttling warning). Gameplay, speed and hitboxes never change.
