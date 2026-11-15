# Known issues

| # | Issue | Steps to reproduce | Expected vs actual | Build / device | Status |
|---|---|---|---|---|---|
| 1 | Coins earned in the current run are written to disk only on pause, upgrade or run end. A force-stop mid-run loses that run's coins. | Start a run, earn coins, `adb shell am force-stop com.ahmedsekhni.pixelsprint` | By design: avoids a disk write on every dodge | v0.9.0, SM-S901B | Accepted |
| 2 | (add anything you find in the Week 8 test plan) | | | | |
