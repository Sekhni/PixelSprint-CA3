# Pixel Sprint: Data-use statement
Build described: v0.9.0 (CA2 vertical slice). Tested on Samsung Galaxy S22 (SM-S901B), Android 16.

**Data collected:** None. The app collects no personal data, identifiers or analytics, and sends nothing off the device.

**Data stored on the device:**
- PlayerPrefs keys: `wallet.coins`, `wallet.level`, `best_score`, `haptics`, `textScale`, `reduce_motion`, `show_overlay`, `perf_mode`, `tier_override`.
- `telemetry.log` in Application.persistentDataPath: local gameplay events (session start, level start/complete/fail, upgrades) with a random 8-character session id, build id, device model and Android version. It is never uploaded. The file grows by a few hundred bytes per run.
- How a player removes it: uninstall the app, or clear its storage in Android Settings.

**Network activity:** None. Internet Access is set so that no INTERNET permission is forced. (Fill in after rebuilding: if dumpsys still lists INTERNET, write which package adds it.)

**Third-party SDKs:** None. The coin shop is a stub (FakePurchaseProvider); no store SDK is included.

**Permissions requested** (paste from `adb shell dumpsys package com.ahmedsekhni.pixelsprint | grep -A6 requested` after building v0.9.0):
- android.permission.VIBRATE: one pulse on crash, can be turned off in Settings.
- (paste the rest here)

**How this would be declared on Google Play (Data safety form):**
- Data collection and security practices: no data collected; on-device data only.
- Data sharing: none.
- Privacy policy URL: required before release on closed, open or production tracks; the internal testing track is exempt.
