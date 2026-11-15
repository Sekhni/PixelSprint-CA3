# Accessibility pass

| Check | Finding / Fix |
|---|---|
| One-handed reach | Swipe works anywhere on screen. Pause button is top-right (150 px at 1080 ref, about 56 dp). Finding: |
| Smallest button >= 48 dp | All menu buttons 150 px tall at 1080 reference width (about 56 dp on the S22). Finding: |
| Display size and text at max | HUD under SafeArea; text truncates instead of spilling outside its box. Finding: |
| Monochromacy | Blocks are red but also solid and tall against a dark road; readable without colour. Finding: |
| Volume at zero | Crash shows a red flash and the Result screen; coins show a +N popup. Finding: |
| Contrast 4.5:1 | White text on #141729 background. Finding: |
| Motion / screen shake toggle | Settings > Reduce motion turns off the camera shake. Done. |
| No timed tap without alternative | No timed taps; the only timed element is the run itself. Finding: |
| Haptics off | Crash is still shown by flash, sound and Result screen. Done. |
| 60 s silent observation | First thing the neighbour got wrong: |
