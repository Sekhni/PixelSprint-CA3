# Economy and telemetry map

Loop: get past an obstacle (+3 coins) -> clear the sprint (+25) -> spend coins on a faster lane switch -> the next run is easier to survive at high speed.
Upgrade cost: 100 x 1.5^level. Lane-switch time: 0.22 s / (1 + 0.35 x level), capped at level 6.

| Event | Parameters (type) | Fires when | Question it answers |
|---|---|---|---|
| session_start | app_version (string), build (string), device_model (string), android (string), tier (id) | Bootstrap.Awake in Boot | which build, device and tier produced this log |
| level_start | level_id (int), attempt (int), coins (int) | countdown ends, run becomes playable | how many retries; entry wealth |
| level_complete | level_id, time_s (float), coins_earned (int), score (int, metres) | runner reaches 600 m | run length and earn rate on success |
| level_fail | level_id, time_s, cause (block / hurdle / bar / quit), lane (int), x (float, player), hit_x (float, obstacle), coins_earned, score | runner hits a block or quits from pause | where and why players die; earn rate on failure |
| upgrade_purchased | upgrade_id (lane_speed), level (int), cost (int), coins_left (int) | inside Wallet.TryUpgrade on success | when the first upgrade lands; spend pacing |

Every line goes to logcat as `[telemetry] ...` and is appended to `telemetry.log` in Application.persistentDataPath (`/storage/emulated/0/Android/data/com.ahmedsekhni.pixelsprint/files/`). Nothing leaves the device and no third-party SDK is used.
