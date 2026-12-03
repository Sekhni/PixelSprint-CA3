# Privacy statement: Pixel Sprint 1.0.0 (versionCode 4)

Checked against the build on 3 Dec 2026 (Week 11 Lab B).

- **Collected or shared:** nothing leaves the phone. The game makes no network calls (`forceInternetPermission` off; it plays the same in airplane mode). No analytics, ads or crash-reporting SDKs. Unity Services (Analytics, Cloud Diagnostics, Ads) are off.
- **What is stored, on the phone only:** coins, upgrade level, best score and settings (PlayerPrefs), and a local event log `telemetry.log` in the app's own folder (run start/end, crash cause, lane, device model, Android version, quality tier). There is no name, account, location or advertising ID.
- **Why:** to save progress and to help me test and balance the game.
- **Optional or required:** required for the game to save progress; nothing is ever sent anywhere.
- **Encrypted in transit:** not applicable, nothing is transmitted.
- **Deletable:** uninstalling the app, or Settings > Apps > Pixel Sprint > Storage > Clear data, deletes everything.
- **Permissions:** VIBRATE (vibration on crash, can be turned off in Settings). Any other permission in `dumpsys` is listed and explained here: ___
- **Packages:** Input System, Adaptive Performance, TextMeshPro and URP collect nothing.
