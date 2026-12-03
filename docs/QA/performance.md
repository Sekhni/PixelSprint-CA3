# Performance: Pixel Sprint 1.0.0

Every number is measured on a phone. Blank = not measured yet.
Evidence: [Perfetto](../CA3/perf/perfetto-2026-12-03.md) · [AGI](../CA3/perf/agi-2026-12-03.md)

## Devices tested
| | Device 1 | Device 2 |
|---|---|---|
| Model / Android | Samsung Galaxy S22 (SM-S901B) / Android 16 | |
| versionCode installed | 4 | 4 |
| Cold start TotalTime ms (3 runs, median) | | |
| Session note (About, one run, Home and back) | | |

APK size (`Builds/Final/PixelSprint-1.0.0-arm64.apk`): ___ MB

## Frame time
Development Build, FT line (`adb logcat -s Unity | findstr FT`), 30 s in the heaviest section (500 m+).

| | avg ms | p99 ms |
|---|---|---|
| Menu | | |
| Gameplay, top speed | | |

## Memory and GC
| Measure | Value |
|---|---|
| TOTAL PSS after 2 min of play (`adb shell dumpsys meminfo com.ahmedsekhni.pixelsprint`) | MB |
| GC allocated per frame (`gc` in the FT line) | B/frame |
| GC collections per 10 s (`collections` in the FT line) | |

## Thermals
10-minute soak, unplugged, brightness 50%, Settings > Performance overlay on.
Battery temperature: `adb shell dumpsys battery | findstr temperature` (312 = 31.2 C).

| Minute | Temp C | Overlay warning / scale | FT avg / p99 |
|---|---|---|---|
| 0 | | | |
| 5 | | | |
| 10 | | | |

Thermal scaling: `ThermalScaler` lowers render scale to 0.85 (step 1) and to 0.7 with a 30 fps cap (step 2) on Adaptive Performance warnings, or after 6 s of frames 20% over budget if AP is inactive. Each change logs a `thermal_step` telemetry line. Gameplay never changes.
`thermal_step` lines seen:

## Before and after per fix (Week 11 Lab B)
Same phone, same section, 30 s, phone cooled 2 min between runs.

| Fix | Before avg / p99 | After avg / p99 | Build (versionCode) |
|---|---|---|---|
| 1. | | | |
| 2. | | | |

One sentence per fix, e.g. "p99 41 ms before, 19 ms after, build 4":
