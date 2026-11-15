# Pixel Sprint: MDA one-pager (scope lock)

**Pitch:** Swipe to switch lanes, jump and slide past obstacles, and reach the finish line as the run speeds up.

## Aesthetics
Quick, simple fun that tests your reflexes. Tension rises because the run speeds up the longer you survive.

## Core mechanics
1. Swipe left or right to switch between two lanes; swipe up to jump; swipe down to slide.
2. The runner moves forward automatically; speed goes from 9 to 16 m/s.
3. Three obstacles, each answered by one move: red block (switch lane), orange hurdle across both lanes (jump), purple overhead bar (slide). Touching any of them ends the run.
4. Every obstacle you pass earns 3 coins; reaching 600 m clears the sprint (+25 coins).
5. Coins buy a faster lane switch (cost 100, 150, 225, 337, 506 ...).

## Dynamics
Blocks come closer together as speed rises, so a late swipe loses the run. Six road pieces are pooled and reused, so play never stutters. A crash shows the Result screen; Play Again starts a new run at once.

## Progression and content
One street lane, 6 road pieces (empty, block, hurdle, bar, zigzag, combo), blocks mirrored at random. The first run starts with block, hurdle, bar in that order to teach each move. A full run is about 45 s. Best distance, coins and upgrade level are saved on the phone.

## Platform features
Portrait, one thumb. Swipe recogniser with thresholds in dp. HUD inside Screen.safeArea. One haptic pulse on crash (can be turned off). Text size Small/Normal/Large. Reduce-motion toggle. Pause on Home, calls, notification shade; Android back pauses or goes up one menu level.

## Performance budget (measured from Week 3 on)
| Metric | Budget |
|---|---|
| Target frame rate | 60 fps (30 on Low tier) |
| Frame time average | 16.7 ms |
| Frame time 99th percentile | under 25 ms |
| GC allocated per frame in play | 0 B |
| Peak memory (TOTAL PSS) | under 400 MB |
| Cold start to interactive | under 3 s |
| APK size | under 80 MB |

## Monetisation and ethics
No ads, no real purchases. A "Buy 500 coins" button exists only as a stub behind IPurchaseProvider, on the Menu screen, never during a run. No loot boxes, no timers that push the player to pay.

## Risks
- The swipe threshold feels wrong on small or large screens. Mitigation: dp-based threshold, tuned on the phone.
- Thermal throttling on long sessions. Mitigation: Balanced mode by default, tier presets.

## Cuts list (most expendable first)
1. High FPS mode
2. Quality tier override in Settings
3. Coin shop stub button
4. Finish gate model (keep the distance goal)
5. Sound effects

Never cut: the swipe verb, pause and resume, the device build.

## Week 6 vertical-slice target
Endless Runner: one biome with 4 to 6 chunk types and one difficulty ramp. (Pixel Sprint: 5 chunk types, speed ramp 9 to 16 m/s.)
