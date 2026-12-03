# Resume tests (Week 11 Lab A, Part D)

Release build, versionCode 4, Samsung Galaxy S22. Logcat open: `adb logcat -s Unity`
Three checks per case: state intact, audio and timers resume once, no exception in Logcat.

| # | Case | Expected | Observed | Pass / Fail | Logcat line if failed |
|---|---|---|---|---|---|
| 1 | Home mid-run, reopen from Recents after 30 s | Pause menu; distance and speed unchanged; Resume continues the same run | | | |
| 2 | Incoming call mid-run, answer, hang up, return | Pauses, sound stops; Resume continues once | | | |
| 3 | Notification shade down and up | Game pauses (focus loss pauses too, same as Home); stays paused until Resume | | | |
| 4 | Power button, unlock after 1 minute | Pause menu, no crash | | | |
| 5 | Rotation (auto-rotate on) | Game is portrait-locked, nothing moves, safe area kept | | | |
| 6 | Process death: Home, `adb shell am kill com.ahmedsekhni.pixelsprint`, reopen from launcher | Starts from Boot to Menu; coins, upgrade level and best score kept (saved on pause) | | | |

## How the timed Awaitables handle pause (Part C)
Pixel Sprint has no repeating timers (no waves, combo or idle ticks), so I did not need a separate ResumeGuard object. The checks:
- **Countdown** (GameManager.Start): counts `Time.deltaTime`, so a pause (timeScale 0) freezes it; it runs once per scene and is cancelled by `destroyCancellationToken`. It cannot fire twice.
- **End-of-run delay** (GameManager.EndRunAsync): starts after `CanPause = false`, so it cannot be paused; cancelled by `destroyCancellationToken`.
- **Flash and coin pop** (FeedbackFx): each restart cancels the old token before making a new one (`Restart`), so two copies never run.
- **Save**: `LifecycleGuard.OnApplicationPause(true)` calls `PlayerPrefs.Save()`, so case 6 keeps progress.
- Back and the notification shade raise `PausedChanged(true)` through `LifecycleGuard.SetPaused`, the same path as Home.
