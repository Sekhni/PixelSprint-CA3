# Test Plan: Pixel Sprint 1.0.0 (Week 8 matrix, Week 11 Lab B)

Owner: Ahmed Sekhni (solo). Build: Release, versionName 1.0.0, versionCode 4.
Resume cases in detail: [docs/CA3/qa/resume-tests.md](../CA3/qa/resume-tests.md).
Only fill a result after doing the test on the phone.

| Test | Steps | Expected | Device | Build | Pass / Fail | Notes |
|---|---|---|---|---|---|---|
| Resume and background | Mid-run press Home, reopen from Recents after 30 s | Pause menu, run continues after Resume (see resume-tests.md) | S22 | 4 | Pass | 6 of 6 resume cases passed, 5 Dec |
| No network | Airplane mode on, cold start, play one run | Same as online: the game makes no network calls | S22 | 4 | Pass | 5 Dec |
| Rotation | Auto-rotate on, turn the phone sideways in Menu, a run and Settings | Stays portrait, no UI drift | S22 | 4 | Pass | Resume case 5, 5 Dec |
| Battery saver | Power saving on, play two runs | Playable, no crash | S22 | 4 | Pass | 5 Dec |
| Low RAM | Mid-run press Home, open 6 to 8 big apps (camera, maps, YouTube), come back | No crash; if killed, restarts from Boot with coins and best score kept | S22 | 4 | Pass | 5 Dec |
| Cold start | Force-stop the app, launch from the icon | Boot then Menu, no crash | S22 | 4 | Pass | 5 Dec. Launch time not measured (needs adb `am start -W`) |
| Warm start | Home, wait 5 s, reopen | Returns to the same screen | S22 | 4 | Pass | 5 Dec |
| Second phone | Install, launch, About, one run, Home and back, Back through menus | Same as S22 | ______ | 4 | | |
