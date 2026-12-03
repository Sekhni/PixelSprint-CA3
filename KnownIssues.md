# Known issues

Full bug list with severity, steps and fixes: [docs/QA/bugs.md](docs/QA/bugs.md).

| # | Issue | Workaround | Status |
|---|---|---|---|
| K1 | Coins earned in the current run are saved only on pause, upgrade or run end. A force-stop mid-run loses that run's coins. | None needed: avoids a disk write on every dodge | Accepted |
| K2 | If frames are slow for 6 s with no Adaptive Performance warning, the lower render scale stays until the app restarts | Restart the app | Accepted (stops quality jumping up and down) |
| K3 | GC bytes per frame shows `n/a` in a Release build | Measure GC with a Development Build | Accepted |
| K4 | Adaptive Performance may be inactive on some phones ("AP inactive" on the overlay) | ThermalScaler falls back to frame time | Accepted |
