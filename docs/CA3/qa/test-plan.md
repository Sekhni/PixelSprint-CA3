# Resilience test plan (build v0.9.0, ___)

| # | Scenario | Trigger | Expected | Pass/Fail | Evidence |
|---|---|---|---|---|---|
| 1 | Resume / background | Home, wait 30 s, relaunch (x10); then force-stop and relaunch | Paused, audio silent, resumes on Resume; coins and best intact after force-stop | | |
| 2 | No network | Airplane mode before launch and mid-play | No hang, no exception (game makes no network calls) | | |
| 3 | Rotation | Rotate mid-play | Portrait stays locked; HUD inside safe area | | |
| 4 | Battery saver | Enable, play 2 minutes | Playable; overlay shows frame rate | | |
| 5 | Low RAM | send-trim-memory, background, open camera + browser 1 min, return | No black screen; if killed, relaunch restores coins | | |
| 6 | Cold and warm start | am start -W | TotalTime recorded; loading screen never hangs | | |

```
adb logcat -c
adb logcat -v time > docs/CA3/qa/logcat-w08-testplan.txt
adb shell input keyevent KEYCODE_HOME
adb shell cmd connectivity airplane-mode enable   # then disable
adb shell settings put system accelerometer_rotation 0
adb shell settings put system user_rotation 1     # then 0
adb shell settings put global low_power 1         # then 0
adb shell am send-trim-memory com.ahmedsekhni.pixelsprint RUNNING_CRITICAL
```
