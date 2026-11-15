# CA2 rubric: where the evidence is

Status key: **Done** = in the build and the repo. **You** = needs your phone, a recording or your own writing before submission.

## A. Core loop vertical slice (30)
| Rubric point | Evidence | Status |
|---|---|---|
| Cohesive, tuned core loop | Swipe to switch lane (red block), up to jump (orange hurdle), down to slide (purple bar). Speed 9 to 16 m/s, goal 600 m. `RunnerPlayer.cs`, `GameManager.cs` | Done |
| Onboarding | First run of each session spawns block, hurdle, bar in that order; on-screen hint until the first move; 2 s countdown. `ChunkSpawner.tutorialOrder`, `GameHud.ShowHint` | Done |
| Feedback | Sounds for lane/jump/slide/coin/crash/win, "+3" coin pop, red flash, camera shake, vibration on crash. `FeedbackFx.cs` | Done |
| One production-ready level | One street lane, 6 pooled road pieces, difficulty ramp, win at 600 m, Result screen with best score | Done |
| Bugs rare and minor | Spawn bug (empty road after ~150 m) found and fixed in `ChunkSpawner.cs`; remaining items in `KnownIssues.md` | Done; add any new ones (You) |

## B. Device readiness and mobile UX (15)
| Rubric point | Evidence | Status |
|---|---|---|
| Pause / resume, focus loss | `LifecycleGuard.cs` (OnApplicationPause / OnApplicationFocus, timeScale 0, audio paused, PlayerPrefs saved) | Done; test 10x on phone (You) |
| Android back button | `BackRouter.cs`: pauses in game, closes panels, Result goes to Menu, ignored while loading, menu root sends app to background | Done |
| Safe areas | `SafeArea.cs` on every canvas; Player Settings "Render outside safe area" on | Done |
| Readable UI, touch targets >= 44 dp | All buttons 150 px tall at 1080 reference (about 56 dp on the S22); Text size Small/Normal/Large (`TextScale.cs`) | Done |
| Basic accessibility | Reduce motion toggle, vibration toggle, colour + shape distinct obstacles, visual feedback without sound | Done |

## C. Stability and performance evidence (20)
| Rubric point | Evidence | Status |
|---|---|---|
| Frame time avg and p99 | `FrameTimeSampler.cs` logs `[Baseline] avg / p99` every 10 s | Tool done; numbers (You) |
| CPU vs GPU | `RenderScaleProbe.cs` Probe button (Development Builds) + Profiler | Tool done; numbers (You) |
| GC allocs per frame | HUD uses `SetText` and updates on change; pooled chunks; no per-frame allocations in game code. Measure in Profiler | Numbers (You) |
| Memory, draw calls / batches | Profiler + `adb shell dumpsys meminfo` | Numbers (You) |
| Thermal soak | `ThermalOverlay.cs` + `AdaptiveBootstrap.cs`; `adb shell dumpsys battery` before/after 10 min | Numbers (You) |
| Cold start, APK size | `MenuReady.cs` logs `[perf] interactive`; `am start -W` | Numbers (You) |
| One bottleneck fixed, before/after | `docs/CA2/baseline/bottleneck-01.md` | Write it up with numbers (You) |
| Device tiers (W9) | `DeviceTier.cs` picks Low/Mid/High quality level (URP-Low/Mid/High) | Done |

All tables and commands: `docs/CA2/baseline/Performance_Baseline.md`.

## D. Technical practices (15)
| Rubric point | Evidence | Status |
|---|---|---|
| Pooling | `ChunkPool.cs` (Stack per piece type, prewarm 4 each), `ChunkSpawner.cs` ring buffer | Done |
| Async / await, no coroutines | `SceneLoader.cs` (Awaitable, progress < 0.9 loop, never hangs), countdown, flash, end-of-run delay; zero `StartCoroutine` in the project | Done |
| Save / load integrity | `WalletSave.cs`, `WalletPersistence.cs` (save on change, flush on pause), best score in `GameSettings.cs` | Done; test force-stop (You) |
| Clean console | Editor console clean after Build Everything | Check release logcat (You) |
| Modular code, repo hygiene | Scripts split by Core / Input / UI / Gameplay / Economy / Telemetry / Performance; CA2-only repo with history | Done |

## E. Reflective journal (10)
| Rubric point | Evidence | Status |
|---|---|---|
| 1,000 to 1,500 words, Description / Evaluation / Analysis / Action, evidence-based, referenced | `docs/CA2/Reflective_Journal.md` (headings and references in place) | Write it yourself (You) |

Suggested evidence to reflect on: adding jump and slide after the scope lock (and why), the spawn bug (symptom, cause, fix), your Baseline numbers against the MDA budget, what you will do for CA3.

## F. Documentation and presentation (10)
| Rubric point | Evidence | Status |
|---|---|---|
| README: controls, device targets, build steps | `README.md` | Done |
| Known Issues | `KnownIssues.md` | Done; add anything new (You) |
| Tagged release | `git tag v0.2-CA2` after the release build | (You) |
| Gameplay video 3 to 5 min | boot from icon, menu, one run, Home and back (pause/resume), close and reopen (coins kept) | (You) |
| Economy and telemetry map | `docs/CA2/Economy_Telemetry_Map.md` | Done |
| LINKS.txt | Repo URL and tag | Done |

## ZIP for Moodle
```
APK/PixelSprint-0.9.0-arm64.apk
Video/gameplay.mp4
Docs/Performance_Baseline.md, Economy_Telemetry_Map.md, Reflective_Journal.md
README.md, KnownIssues.md, LINKS.txt
```
