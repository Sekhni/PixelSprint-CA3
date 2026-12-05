# Resume tests (Week 11 Lab A, Part D)

Development Build 1.0.0 (4) with the FeedbackFx fix, Samsung Galaxy S22, Android 16. Tested 5 Dec 2026 by Ahmed Sekhni. Logcat open: `adb logcat -s Unity`
Three checks per case: state intact, audio and timers resume once, no exception in Logcat.

| # | Case | Expected | Observed | Pass / Fail | Logcat line if failed |
|---|---|---|---|---|---|
| 1 | Home mid-run, reopen from Recents after 30 s | Pause menu; distance and speed unchanged; Resume continues the same run | As expected | Pass | — |
| 2 | Incoming call mid-run, answer, hang up, return | Pauses, sound stops; Resume continues once | As expected | Pass | — |
| 3 | Notification shade down and up | Game pauses (focus loss pauses too, same as Home); stays paused until Resume | As expected | Pass | — |
| 4 | Power button, unlock after 1 minute | Pause menu, no crash | As expected | Pass | — |
| 5 | Rotation (auto-rotate on) | Game is portrait-locked, nothing moves, safe area kept | As expected | Pass | — |
| 6 | Process death: Home, then swipe the app away in Recents (instead of `adb shell am kill`), reopen from launcher | Starts from Boot to Menu; coins, upgrade level and best score kept (saved on pause) | As expected | Pass | — |

## How the timed Awaitables handle pause (Part C)
Pixel Sprint has no repeating timers (no waves, combo or idle ticks), so I did not need a separate ResumeGuard object. The checks:
- **Countdown** (GameManager.Start): counts `Time.deltaTime`, so a pause (timeScale 0) freezes it; it runs once per scene and is cancelled by `destroyCancellationToken`. It cannot fire twice.
- **End-of-run delay** (GameManager.EndRunAsync): starts after `CanPause = false`, so it cannot be paused; cancelled by `destroyCancellationToken`.
- **Flash and coin pop** (FeedbackFx): each restart cancels the old token before making a new one (`Restart`), so two copies never run.
- **Save**: `LifecycleGuard.OnApplicationPause(true)` calls `PlayerPrefs.Save()`, so case 6 keeps progress.
- Back and the notification shade raise `PausedChanged(true)` through `LifecycleGuard.SetPaused`, the same path as Home.

Result: 6 of 6 passed on the S22 (results reported by the tester; the Console was not attached during these six cases).
