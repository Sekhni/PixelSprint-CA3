# Release checklist (Week 12 Lab A)

| # | Item | Value seen | Tick |
|---|---|---|---|
| 1 | versionCode bumped / versionName | 4 / 1.0.0 | [ ] |
| 2 | Release keystore (Custom Keystore, same as CA1, backed up outside repo, no passwords committed) | pixelsprint-release.keystore, alias pixelsprint | [ ] |
| 3 | Development Build, Autoconnect Profiler, Deep Profiling, Script Debugging all off; FrameTimeSampler off in release (`Debug.isDebugBuild`), Probe button hidden in release | | [ ] |
| 4 | No Quit / Exit button, no reachable `Application.Quit()`; Back from main menu sends the app to the background | none in code | [ ] |
| 5 | About / Build Info reachable from main menu (Settings > About): title, version, build date, device | | [ ] |
| 6 | Permissions minimal (dumpsys list below) | | [ ] |
| 7 | Target API = highest installed; Minimum API 26. Play target API floor today: ___ | target ___ | [ ] |
| 8 | Adaptive launcher icon (foreground + background), home screen shows it, not the Unity logo | | [ ] |

## dumpsys on the phone
```
adb shell dumpsys package com.ahmedsekhni.pixelsprint | findstr version
adb shell dumpsys package com.ahmedsekhni.pixelsprint | findstr /C:"permission"
adb shell dumpsys package com.ahmedsekhni.pixelsprint | findstr DEBUGGABLE
adb shell cmd package resolve-activity --brief com.ahmedsekhni.pixelsprint
adb shell am force-stop com.ahmedsekhni.pixelsprint
adb shell am start -W -n <activity printed by resolve-activity>
```
| Field | S22 | Device 2 |
|---|---|---|
| versionCode / versionName | | |
| targetSdk | | |
| Requested permissions | | |
| DEBUGGABLE absent? | | |
