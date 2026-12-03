# Test Plan: Pixel Sprint 1.0.0 (Week 8 matrix, Week 11 Lab B)

Owner: Ahmed Sekhni (solo). Build: Release, versionName 1.0.0, versionCode 4.
Resume cases in detail: [docs/CA3/qa/resume-tests.md](../CA3/qa/resume-tests.md).
Only fill a result after doing the test on the phone.

| Test | Steps | Expected | Device | Build | Pass / Fail | Notes |
|---|---|---|---|---|---|---|
| Resume and background | Mid-run press Home, reopen from Recents after 30 s | Pause menu, run continues after Resume (see resume-tests.md) | S22 | 4 | | |
| No network | Airplane mode on, cold start, play one run | Same as online: the game makes no network calls | S22 | 4 | | |
| Rotation | Auto-rotate on, turn the phone sideways in Menu, a run and Settings | Stays portrait, no UI drift | S22 | 4 | | |
| Battery saver | Power saving on, play two runs | Playable, no crash | S22 | 4 | | |
| Low RAM | Mid-run: `adb shell am send-trim-memory com.ahmedsekhni.pixelsprint RUNNING_CRITICAL`, then open 6 to 8 big apps and come back | No crash; if killed, restarts from Boot with coins and best score kept | S22 | 4 | | |
| Cold start | `adb shell am force-stop ...` then `am start -W` (x3) | Menu appears; TotalTime in performance.md | S22 | 4 | | |
| Warm start | Home, wait 5 s, `am start -W` | Returns to the same screen | S22 | 4 | | |
| Second phone | Install, launch, About, one run, Home and back, Back through menus | Same as S22 | ______ | 4 | | |
