# Reflective Development Journal: Pixel Sprint (CA3)

Ahmed Sekhni. Pixel Sprint v1.0.0, Unity 6.6, Android (Samsung Galaxy S22).

> Anything in [square brackets] is a number I still have to measure on my phone. I will not guess these.

## 1. Introduction

Pixel Sprint is a portrait, one-thumb endless runner. You swipe left and right to change lane past dumpsters, swipe up to jump a low barrier and swipe down to slide under a beam. The speed goes up from 9 to 16 m/s and you win at 600 m. Coins from dodging buy a faster lane switch. My goal from the start was a small game that works well on a real phone, not a big game that is half finished.

## 2. Timeline of decisions

**CA1 (MDA and scope lock).** I wrote my MDA one-pager: portrait, one thumb, two lanes, dodge blocks, 60 fps, best score saved, vibration on crash and safe area. I locked the scope to this so I would not run out of time.

**Week 5.** I made four scenes (Boot, Menu, Game, Result). Boot holds one persistent App object with the scene loader, settings and wallet, so they are never created twice. The road is made of pooled pieces.

**Week 6.** I added coins, one upgrade and local telemetry (logcat plus a file on the phone). I decided not to use an analytics SDK because the game needs no network and it keeps the APK simple.

**Week 7 and 8.** I added the frame-time logger, the performance overlay and Adaptive Performance. I made a release-signed APK and installed it on my S22. Risk addressed: I kept the keystore outside the repo and wrote down its fingerprint in the README.

**Week 9 (pivot).** Only moving left and right got boring fast, so I added jump and slide. This broke my scope lock, but it used the same swipe code and the same road pieces, so the cost was small. I also changed the cubes into free 3D models (Quaternius robot, Kenney city kit) but kept the cubes as the hitboxes.

**CA2 week (scope cuts).** I removed everything that was not in the rubric: a coin shop with fake purchases, a performance-mode menu and extra scenes. Less code meant fewer bugs. I also got locked out of my GitHub account by two-factor authentication on the deadline day. I fixed it by cloning my repo with its full history and pushing it to a new account. The lesson was to keep backup codes somewhere safe.

**CA3 (ship it).** I did not add new gameplay. I added things that make the game ready for a phone: the game now lowers its graphics when the phone gets hot, the About screen shows the build date, and the frame-time log also shows memory and garbage. Then I tested, measured and asked players. The FAQ says a narrow, polished slice is better than a wide, unstable one, and I agree.

**Week 12 (dry run).** A classmate watched my presentation. [Keep: ___. Change: ___.] [What I changed in the last days.]

## 3. Technical deep-dive 1: object pooling and the empty road bug

The road is made of six types of pieces (empty, dumpster, barrier, beam, zigzag and combo). Creating and destroying them during a run would make garbage and cause frame spikes, so `ChunkPool` makes four of each type at the start and keeps them in a `Stack` per type. When a piece goes behind the camera it is turned off and pushed back; the spawner then pops one and moves it to the front. After the start, the number of objects never grows (Nystrom, 2014).

The hardest bug in the whole project was in the spawner. After about 150 m the road went empty. The rule was "after every six obstacle pieces, add one empty rest piece", written as `obstacleCount % 6 == 0`. The problem is that `obstacleCount` only goes up when an obstacle is added. When it reached 6, the game added an empty piece, the count stayed at 6, and the rule was true again forever.

I first made the bug happen on purpose in Unity, then printed the spawn order to see it clearly instead of guessing. The fix was a second counter, `sinceBreather`, that goes back to zero after every rest piece. I learned that when a rule depends on a counter, I have to check that the counter can still change after the rule fires.

## 4. Technical deep-dive 2: Awaitable scene loading and lifecycle

Scene loading uses `async Awaitable` instead of coroutines (Unity Technologies, 2026a). The loader sets `allowSceneActivation = false`, then waits while `progress < 0.9`. This matters because with activation off, `isDone` never becomes true, so `while (!op.isDone)` would hang the loading screen forever. A `try/finally` always hides the loading screen, and a static `IsLoading` flag stops a second load from starting in the middle of the first.

Lifecycle is handled in one place, `LifecycleGuard`. When the app goes to the background (Home, a call, the power button), `OnApplicationPause(true)` saves PlayerPrefs straight away and pauses the run. When the notification shade comes down, `OnApplicationFocus(false)` pauses too. I made resuming a player choice: the game stays on the pause menu until you press Resume, because jumping straight back into a run at 16 m/s is unfair. Pausing is only allowed while a run is active (`CanPause`), so the menu never freezes behind an invisible pause. The Android back button goes through one `BackRouter`, which closes the top panel, pauses a run, or sends the app to the background from the main menu.

## 5. Performance story

**What I measured.** In CA2 I only had Editor numbers (about 16.9 ms average and 18 ms 99th percentile) and the APK size (35.9 MB). I wrote in my CA2 action plan that phone measurements were my biggest gap. For CA3 I extended `FrameTimeSampler` so every 10 seconds it logs the average and 99th percentile frame time, the GC bytes allocated per frame, the number of garbage collections and the memory in use, using `ProfilerRecorder` (Unity Technologies, 2026b). The per-frame part reuses two arrays, so measuring does not create garbage itself.

On my S22 (Development Build, FT line) the game runs at [avg] ms average and [p99] ms 99th percentile during a run, with [MB] MB total memory (PSS). In a Development Build it allocates [B] bytes per frame during a run and [n] garbage collections every 10 seconds. Cold start is [ms] ms (median of 3).

**What I changed.** The brief asks for the game to degrade gracefully as the phone gets hot. Before CA3 my game only showed the temperature warning on the overlay; it did nothing about it. I added `ThermalScaler`. When Adaptive Performance (Unity Technologies, 2026c) says throttling is close, it lowers the render scale to 0.85. When the phone is throttling, it lowers it to 0.7 and caps the game at 30 fps. Some phones do not support Adaptive Performance, so there is a backup: if three 2-second windows in a row miss the frame budget by 20%, it steps down anyway. Speed, hitboxes and controls never change, only the picture, because playability matters more than graphics. Every change writes a `thermal_step` line to telemetry so I can prove it happened.

**Before and after.** I ran a 10-minute soak test with the CA2 build (v0.9.0) and then with the CA3 build (v1.0.0), on the same phone, unplugged, at 50% brightness, letting the phone cool in between.

| | Before (v0.9.0) | After (v1.0.0) |
|---|---|---|
| avg / p99 ms at minute 10 | [ ] / [ ] | [ ] / [ ] |
| Battery temperature at minute 10 | [ ] C | [ ] C |

[2 or 3 sentences: did the after build stay smoother or cooler? If nothing changed because the S22 never got hot enough to throttle, say that honestly, and say what the fallback would do on a weaker phone.]

## 6. Testing and player feedback

I tested the seven cases in `docs/QA/test-plan.md` (resume, no network, rotation, battery saver, low RAM, cold and warm start) and the six resume cases from Week 11 (Home, a phone call, the notification shade, screen lock, rotation and process death). [__] of 13 passed on my S22. A Perfetto trace of the fastest part of the run showed [jank rate]% of frames over 16.7 ms, and AGI showed [draw calls] draw calls. [Mention any bug you found, its ID and how you fixed it.]

[__] people played the game and filled in my survey. The main insights were: [insight 1], [insight 2] and [insight 3]. Because of this I changed [change 1] and [change 2]. [One sentence on whether the change helped.]

## 7. What I would do differently

I would measure on the phone from Week 3, not at the end. Most of my CA2 performance section was Editor numbers, and the Editor does not tell you about heat, memory or how a real touch screen feels. I would also play-test with other people earlier, because I always knew where the obstacles were, so I could not judge how hard the game was for a new player. Finally, I would keep the scope lock. Jump and slide made the game better, but I was lucky they were cheap to add.

## 8. AI-assisted coding statement

I used Claude (Anthropic, 2026), an AI assistant, for most of this project. It wrote first versions of the scripts from the weekly lab sheets, the editor script that builds the scenes and prefabs, the short sound effects (generated with code, not downloaded), and drafts of my documents, including first drafts of this journal and the QA templates. I edited them myself.

**Where it helped.** It was fast at turning lab instructions into working code, and it explained things I did not know, such as why `isDone` never becomes true when scene activation is off, and how to read the Profiler.

**Where I corrected it.** I am responsible for the code I ship, so I tested everything in Unity and on my phone, and a lot of AI output was wrong the first time:
- Its code did not compile (ambiguous TextMeshPro `SetText` calls). I found the error in Unity and had it fixed.
- The empty-road bug was in the generated spawner. I only found it by playing past 150 m.
- The robot model was the wrong size twice, and the animation kept running during pause and after death. I saw this when play-testing and asked for each fix.
- It tended to build too much (a coin shop, fake purchases, extra settings). I told it to keep the game simple and removed what was not in the brief.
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
