# Reflective Development Journal: Pixel Sprint (CA3)

Ahmed Sekhni. Pixel Sprint v1.0.0, Unity 6.6, Android (Samsung Galaxy S22).

## 1. Introduction

Pixel Sprint is a portrait, one-thumb runner. You swipe left or right to dodge dumpsters, up to jump a barrier and down to slide under a beam. Speed rises from 9 to 16 m/s and you win at 600 m. Coins from dodging buy a faster lane switch. My goal was a small game that works well on a real phone, not a big one that is half finished.

## 2. Timeline of decisions

**CA1 (MDA and scope lock).** My MDA one-pager fixed the scope: portrait, one thumb, two lanes, 60 fps, best score saved, vibration on crash, safe area.

**Week 5.** Four scenes (Boot, Menu, Game, Result). Boot holds one persistent App object with the loader, settings and wallet. The road is pooled.

**Week 6.** Coins, one upgrade and local telemetry. No analytics SDK, because the game needs no network.

**Week 7 and 8.** Frame-time logger, performance overlay, Adaptive Performance, and a release-signed APK on my S22. The keystore stays outside the repo.

**Week 9 (pivot).** Only changing lanes got boring, so I added jump and slide. This broke my scope lock, but it reused the swipe code and road pieces. I swapped the cubes for free models (Quaternius, Kenney) but kept the cubes as hitboxes.

**CA2 week (scope cuts).** I removed everything not in the rubric: a coin shop with fake purchases, a performance-mode menu and extra scenes. I was also locked out of GitHub by two-factor authentication on deadline day, and pushed a clone with full history to a second account. Lesson: keep backup codes.

**CA3 (ship it).** No new gameplay. I added thermal scaling, a build date on the About screen and memory/garbage logging, then tested, measured and asked players. A narrow, polished slice beats a wide, unstable one.

**Week 12 (final days).** Testing on the phone found five bugs the Editor never showed (B11 to B15), and measuring found the garbage problem. I fixed all of them and made the final release build on 6 Dec.

## 3. Technical deep-dive 1: object pooling and the empty road bug

The road is made of six types of pieces (empty, dumpster, barrier, beam, zigzag and combo). Creating and destroying them during a run would cause garbage and spikes, so `ChunkPool` makes four of each at the start and keeps them in a `Stack` per type. A piece behind the camera is turned off and pushed back, and the spawner pops one for the front, so the object count never grows (Nystrom, 2014).

The hardest bug in the whole project was in the spawner. After about 150 m the road went empty. The rule was "after every six obstacle pieces, add one empty rest piece", written as `obstacleCount % 6 == 0`. The problem is that `obstacleCount` only goes up when an obstacle is added. When it reached 6, the game added an empty piece, the count stayed at 6, and the rule was true again forever.

I reproduced it in Unity and printed the spawn order instead of guessing. The fix was a second counter, `sinceBreather`, reset after every rest piece. Lesson: when a rule depends on a counter, check the counter can still change after the rule fires.

## 4. Technical deep-dive 2: Awaitable scene loading and lifecycle

Scene loading uses `async Awaitable` instead of coroutines (Unity Technologies, 2026a). The loader sets `allowSceneActivation = false`, then waits while `progress < 0.9`. This matters because with activation off, `isDone` never becomes true, so `while (!op.isDone)` would hang the loading screen forever. A `try/finally` always hides the loading screen, and a static `IsLoading` flag stops a second load from starting in the middle of the first.

Lifecycle lives in one place, `LifecycleGuard`. Going to the background (Home, a call, the power button) calls `OnApplicationPause(true)`, which saves PlayerPrefs at once and pauses the run; the notification shade pauses through `OnApplicationFocus(false)`. The game waits on the pause menu until you press Resume, because dropping straight back in at 16 m/s is unfair. The back button goes through one `BackRouter`, which closes a panel, pauses a run, or backgrounds the app from the menu.

## 5. Performance story

**What I measured.** In CA2 I only had Editor numbers (16.9 ms average, 18 ms 99th percentile), and my action plan said phone measurements were my biggest gap. For CA3 `FrameTimeSampler` logs, every 10 seconds, the average and 99th percentile frame time, GC bytes per frame, garbage collections and memory, using `ProfilerRecorder` (Unity Technologies, 2026b). It reuses two arrays, so measuring makes no garbage itself.

I read these lines by connecting Unity's Console to a Development Build over USB. On my S22 the game holds a steady 60 fps: the average frame time is 16.68 ms on the menu and during a full 600 m run, and the 99th percentile is between 16.74 and 16.83 ms. Memory in use is 243 to 348 MB, and the managed heap is only 3.3 to 3.9 MB. During steady play there were no garbage collections at all.

**What I changed.** Frame time was at the cap, but the garbage surprised me: 4 bytes per frame on the menu, 29 to 52 during a run. It came from my own feedback code. The "+3" coin pop and the crash flash were `async Awaitable` methods calling `NextFrameAsync(token)` every frame, which registers on the token each time, and every dodge made a new linked `CancellationTokenSource`. I rewrote both as simple timers in `Update`, which allocate nothing. In Week 5 I was proud of using Awaitables everywhere; I still use them for scene loading, which runs once, but not for per-frame effects.

**Before and after.** Same phone, same full 600 m run, Development Build 1.0.0 (code 4):

| | Before | After |
|---|---|---|
| GC allocated per frame during a run | 39.8 B (29 to 52) | 4.3 B (4 to 5) |
| 99th percentile frame time | 16.78 to 16.83 ms | 16.75 to 16.76 ms |
| Garbage collections during play | 0 per 10 s | 0 per 10 s |

Gameplay garbage is now the same as the menu. Frame time did not change noticeably because the S22 was already at 60 fps, but less garbage means fewer collections, and fewer hitches, in long sessions or on weaker phones. Console screenshots are in `docs/CA3/perf/`.

I also added the thermal scaling the brief asks for. `ThermalScaler` lowers the render scale to 0.85 when Adaptive Performance (Unity Technologies, 2026c) warns of throttling, and to 0.7 with a 30 fps cap while throttling. My S22 reports "AP inactive", so the backup matters: three 2-second windows 20% over budget also step it down. The step stayed at 0 in every window I measured, so honestly I have not seen it trigger on my phone; it is there for weaker phones, and it only changes picture quality, never gameplay.

## 6. Testing and player feedback

All six Week 11 resume cases passed on my S22: Home, a phone call, the notification shade, screen lock, rotation, and killing the app from Recents. Coins survived the kill because the game saves on pause, not on quit.

The phone found bugs the Editor never showed: at Large text size the coin count vanished and the title read "PIXEL SPRI" (B11, B12), About let Settings show through (B15), and the street lamps floated (B13). All are fixed and listed in `docs/QA/bugs.md`.

[__] people played the game and filled in my survey. The main insights were: [insight 1], [insight 2] and [insight 3]. Because of this I changed [change 1] and [change 2]. [One sentence on whether the change helped.]

## 7. What I would do differently

I would measure on the phone from Week 3, not at the end; the Editor tells you nothing about heat, memory or a real touch screen. I would play-test with other people earlier, because I knew where every obstacle was. And I would cut earlier: I built a coin shop with fake purchases and then deleted it for CA2.

## 8. AI-assisted coding statement

I used Claude (Anthropic, 2026), an AI assistant, for most of this project: first versions of the scripts from the lab sheets, the editor script that builds the scenes, the sound effects (generated with code), and drafts of my documents, including this journal and the QA templates, which I edited.

**Where it helped.** It was fast at turning lab instructions into working code, and it explained things I did not know, such as why `isDone` never becomes true when scene activation is off, and how to read the Profiler.

**Where I corrected it.** I am responsible for the code I ship, so I tested everything in Unity and on my phone, and a lot of AI output was wrong the first time:
- Its code did not compile (ambiguous TextMeshPro `SetText` calls). I found the error in Unity and had it fixed.
- The empty-road bug was in the generated spawner. I only found it by playing past 150 m.
- The robot was the wrong size twice, and the run animation kept going during pause and after death. I saw this when play-testing.
- It told me the street lamps were fixed when the file had not even reached my computer. I could see on my phone that they still floated, so I made it check again.
- It tended to build too much (a coin shop, extra settings). I told it to keep the game simple.
- Once it said a crash was in the wrong lane. The telemetry showed the player and the obstacle were both at x = 1.60, so I did not change the working hit code.

The lesson is that AI saves time on typing, but testing on the real device is still my job.

## References

Android Developers (2026) *App startup time*. Available at: https://developer.android.com/topic/performance/vitals/launch-time (Accessed: 3 December 2026).

Anthropic (2026) *Claude* [AI assistant]. Available at: https://claude.ai (Accessed: 3 December 2026).

Hunicke, R., LeBlanc, M. and Zubek, R. (2004) 'MDA: A formal approach to game design and game research', *Proceedings of the AAAI Workshop on Challenges in Game AI*.

Kenney (2026) *City Kit (Roads)* [3D assets, CC0]. Available at: https://www.kenney.nl/assets/city-kit-roads (Accessed: 12 November 2026).

Nystrom, R. (2014) *Game Programming Patterns*. Genever Benning.

Quaternius (n.d.) *LowPoly Robot* [3D asset, CC0]. Available at: https://quaternius.itch.io/lowpoly-robot (Accessed: 12 November 2026).

Unity Technologies (2026a) *Unity 6.6 Manual: Awaitable*. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.html (Accessed: 15 November 2026).

Unity Technologies (2026b) *Unity 6.6 Scripting API: ProfilerRecorder*. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Unity.Profiling.ProfilerRecorder.html (Accessed: 3 December 2026).

Unity Technologies (2026c) *Adaptive Performance*. Available at: https://docs.unity3d.com/Packages/com.unity.adaptiveperformance@latest (Accessed: 3 December 2026).
