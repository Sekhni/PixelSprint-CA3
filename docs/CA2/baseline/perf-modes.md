# Performance modes

| Mode | targetFrameRate | Render scale | Frame time avg (ms) | 99th (ms) | Bottleneck | Panel Hz |
|---|---|---|---|---|---|---|
| Balanced (default) | 60 (30 on Low) | tier value (Low 0.75, Mid 0.9, High 1.0) | | | | |
| High FPS | 120 | 0.8 | | | | |

Logcat proof: lines starting `[perf] perf_mode=` and `[AP]` in logcat-ap-events.txt. Screenshots: perf-modes/balanced.png, perf-modes/high-fps.png.
