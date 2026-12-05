# Bugs: Pixel Sprint (severity-ranked)

S1 blocker: crash, data loss, cannot progress or resume. S2 major: broken feature with a workaround, or frame spikes over 33 ms in normal play. S3 minor: visual glitch, text, sound.
Owner of every entry: Ahmed Sekhni. Device: Samsung Galaxy S22 unless noted.

## Open / from CA3 testing
| ID | Sev | Frequency | Repro steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|
| B11 | S2 | Every run with Text size Large | Settings > Text size Large, start a run: coin count at the top-left is gone | S22 / 4 | Fixed 3 Dec | Text boxes used Truncate overflow, which hides a whole line that is taller than its box. Changed to Overflow and made the coin box taller (PixelSprintSetup.cs). Checked in Editor at Large and on the S22 |
| B12 | S3 | Always with Text size Large | Settings > Text size Large: menu title reads "PIXEL SPRI" | S22 / 4 | Fixed 3 Dec | Title is now a fixed-size logo (not scaled by Text size) and does not wrap |
| B13 | S3 | Always | Street lamp arms point away from the road | S22 / 4 | Fixed 3 Dec | Swapped the left/right lamp rotation so both arms face the road |
| B14 | S3 | Every run (about one dodge per second) | Development Build, play a run, read the FT line: gc 29 – 52 B/frame during play vs 4 B/frame on the menu | S22 / 4 | Fixed 5 Dec | Coin pop and flash used `async Awaitable` + `NextFrameAsync(token)`, which registers on the token every frame. Rewritten as timers in `Update`. After: 4 – 5 B/frame (see performance.md) |
| B15 | S3 | Always | Settings > About: the Settings screen shows through behind About, two Close buttons visible | S22 / 4 | Fixed 5 Dec | Panel background alpha 0.96 -> 1 (solid) in PixelSprintSetup.cs |
| B16 | | | (resume-tests failures, survey bug tags go here) | | | |

## Fixed during development
| ID | Sev | Frequency | Repro steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|
| B01 | S1 | Every run | Play past 150 m: no more obstacles to 600 m | S22 / 2 | Fixed | Rest-piece rule `count % 6` got stuck at 6; new `sinceBreather` counter resets after each rest piece |
| B02 | S1 | Always | Open project: CS0121 ambiguous call in GameHud.cs | Editor | Fixed | Cast SetText arguments to float |
| B03 | S1 | Always | Build Everything, Play: "Object you want to instantiate is null" | Editor | Fixed | Builder reloads chunk prefabs from disk |
| B04 | S2 | Every pause / crash | Pause or crash: robot keeps running | S22 / 3 | Fixed | Animator states: Idle at start, frozen on pause, Death, Dance |
| B05 | S3 | Always | Robot far too big, then too small | S22 / 3 | Fixed | Fit by mesh height, set up Animator before fitting |
| B06 | S3 | Always | Low barrier model looked stretched | S22 / 3 | Fixed | Kenney construction barrier fitted to the hitbox |
| B07 | S3 | Always | Street lamps on the road | S22 / 3 | Fixed | Lamps on the curbs, road 4.6 m wide |
| B08 | S3 | Always | "No audio listeners" log spam | Editor | Fixed | One AudioListener on the persistent App |
| B09 | S3 | Large text | Missing ellipsis glyph warning | Editor | Fixed | Overflow set to Truncate |
| B10 | — | Once | "Died in the wrong lane" | S22 / 3 | Not a bug | Telemetry: x = 1.60, hit_x = 1.60. Added both to `level_fail` |

## Known issues (workarounds)
| ID | Issue | Workaround |
|---|---|---|
| K1 | Coins from the current run are saved on pause, upgrade or run end; force-stop mid-run loses that run's coins | None needed, avoids a disk write on every dodge |
| K2 | Frame-time thermal step stays until restart (no AP warning case) | Restart the app |
| K3 | GC per frame only shows in a Development Build | Measure GC with a Development Build |
