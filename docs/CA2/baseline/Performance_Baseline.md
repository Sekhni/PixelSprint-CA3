# Performance Baseline Sheet: Pixel Sprint

Fill every blank from the phone. Do not guess; leave a field empty if it was not measured.
Package: `com.ahmedsekhni.pixelsprint`. Logcat filter: `adb logcat -s Unity`.

## Device
| Field | Value |
|---|---|
| Device model, SoC, RAM | Samsung Galaxy S22 (SM-S901B), ___, ___ GB |
| Android version, graphics API, panel Hz | Android 16, Vulkan, ___ Hz |
| Battery health estimate | ___ (`adb shell dumpsys battery`) |
| Tier picked by DeviceTier | ___ (logcat line `[tier] tier=...`) |

## Frame time and rendering
| Field | Row 1 (v0.9.0 release) |
|---|---|
| Date, commit, versionName / versionCode, Release or Dev, Unity version | ___, ___, 0.9.0 / ___, Release, 6000.6.4f1 |
| Target fps / render scale | 60 / ___ |
| Menu: avg ms / p99 ms (`[Baseline]` line) | |
| Steady gameplay: avg ms / p99 ms | |
| Worst case (500 m+, top speed): avg ms / p99 ms | |
| CPU main thread ms vs Gfx.WaitForPresentOnGfxThread ms | |
| RenderScaleProbe: frame time full / half scale, verdict | |
| GC allocated per frame (bytes), allocating markers | |
| Peak Total Reserved (MB) / TOTAL PSS (MB) | |
| Worst case: SetPass / batches / triangles | |
| Cold start TotalTime ms (median of 3) / `[perf] interactive` s | |
| Warm start TotalTime ms | |
| Scene load ms (`[perf] scene Game loaded in`) | |
| APK size (MB) | |

## Bottleneck fixed (before / after)
2 to 3 sentences: what it was, the change, the metric before and after. See bottleneck-01.md.

## Thermals (10-minute soak, Balanced)
| Field | Value |
|---|---|
| Start temperature (C) / time | |
| End temperature (C), 10-minute delta | |
| Overlay level at minute 0 / 5 / 10 | |
| First ThrottlingImminent (minute) | |
| Throttling observed (yes/no, minute) | |
| Frame time before: mean / p99 | |
| Frame time after: mean / p99 | |
| Conditions | unplugged, brightness 50%, case off, ambient ~__ C |

## Memory budget (Week 9)
| Category | Budget (MB) | Measured (MB) | Inside? |
|---|---|---|---|
| Textures | 30 | | |
| Audio | 2 | | |
| Managed heap | 20 | | |
| TOTAL PSS | 400 | | |

## Commands
```
# frame time: play 20 s per state, copy the second [Baseline] line
adb logcat -s Unity | findstr Baseline
# memory after 2 min of play
adb shell dumpsys meminfo com.ahmedsekhni.pixelsprint | findstr "TOTAL PSS"
# cold start x3
adb shell cmd package resolve-activity --brief com.ahmedsekhni.pixelsprint
adb shell am force-stop com.ahmedsekhni.pixelsprint
adb shell am start -W -n com.ahmedsekhni.pixelsprint/com.unity3d.player.UnityPlayerActivity
# time to interactive and scene loads
adb logcat -s Unity | findstr perf
# temperature (tenths of a degree)
adb shell dumpsys battery | findstr temperature
# APK size (PowerShell)
(Get-Item releases\PixelSprint-0.9.0-arm64.apk).Length / 1MB
```
