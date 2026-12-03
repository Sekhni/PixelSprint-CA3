# Presentation video plan (Week 12 Lab B), about 10 minutes

Slides as PDF: `docs/Slides/PixelSprint_CA3.pdf` (6 slides). Record with OBS (PDF + scrcpy side by side) or join clips.

| Time | Slide | What the viewer sees / I say |
|---|---|---|
| 0:00-1:00 | 1 Hook | Pixel Sprint, one-thumb portrait runner; feeling: quick tension and "one more go" (MDA: challenge). My name. |
| 1:00-1:30 | 2 Core loop | Diagram: run → dodge (+3 coins) → crash or win at 600 m → upgrade lane switch → run again |
| 1:30-5:00 | Gameplay (phone) | Cold start, Settings > overlay on, a run (dodge, jump, slide), **Home and resume**, crash → Result → Upgrade → Play Again, **About screen**, Back out |
| 5:00-6:30 | 3 Polished lane | The 600 m sprint with Kenney/Quaternius models, tutorial order, feedback (sound, flash, haptic). Pooling: no objects created during a run. Tiers: Low 30 fps, Mid/High 60. |
| 6:30-8:00 | 4 Performance | FT avg/p99 before and after, soak result, Perfetto screenshot, thermal overlay in the footage, ThermalScaler steps |
| 8:00-9:15 | 5 Tough problems | Empty road after 150 m (`% 6` stuck → second counter). Loading hang (`isDone` → `progress < 0.9`). |
| 9:15-10:00 | 6 Lessons | Measure on the phone early; test with other people; keep scope small (cut earlier: coin shop); AI is fast but I test everything |

Gameplay capture: `scrcpy --record=gameplay.mp4`, or `adb shell screenrecord /sdcard/gameplay.mp4` (3 min max) then `adb pull /sdcard/gameplay.mp4`.
90-second capture for Builds/Final: `adb shell screenrecord --time-limit 90 /sdcard/final.mp4` then `adb pull /sdcard/final.mp4 Builds/Final/final-playthrough.mp4`.
