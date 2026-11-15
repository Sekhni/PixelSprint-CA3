using System;
using UnityEngine;

// Week 5 Lab A: state machine (Ready -> Playing <-> Paused -> Won/Lost) with a StateChanged event.
// Week 6 Lab B: level_start / level_complete / level_fail telemetry on each transition.
// One Update drives the player, the spawner, hit tests and the HUD, so the order is fixed.
public class GameManager : MonoBehaviour
{
    public enum GameState { Ready, Playing, Paused, Won, Lost }

    public static GameManager Instance { get; private set; }
    public GameState State { get; private set; } = GameState.Ready;
    public event Action<GameState> StateChanged;

    [Header("Scene references")]
    [SerializeField] RunnerPlayer player;
    [SerializeField] ChunkSpawner spawner;
    [SerializeField] FeedbackFx fx;
    [SerializeField] GameHud hud;
    [SerializeField] Transform finishGate;

    [Header("Tuning")]
    public int levelId = 1;
    public float goalDistance = 600f;     // metres; about 45 s at the default ramp
    public float startSpeed = 9f;         // m/s
    public float maxSpeed = 16f;
    public float acceleration = 0.18f;    // m/s per second
    public int coinsPerDodge = 3;
    public int winBonus = 25;
    public float countdownSeconds = 2f;

    static int attempt;                   // retries of this lane in this session

    float speed, startTime;
    int coinsEarned, lastDistance = -1;
    GameState stateBeforePause;

    public float Distance => player ? Mathf.Max(0f, player.Z) : 0f;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void OnEnable()
    {
        LifecycleGuard.PausedChanged += OnPausedChanged;
        if (Wallet.Instance) Wallet.Instance.Changed += OnWalletChanged;
    }

    void OnDisable()
    {
        LifecycleGuard.PausedChanged -= OnPausedChanged;
        if (Wallet.Instance) Wallet.Instance.Changed -= OnWalletChanged;
        if (player)
        {
            player.LaneChanged -= OnLaneChanged;
            player.Jumped -= OnJumped;
            player.Slid -= OnSlid;
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (LifecycleGuard.Instance) LifecycleGuard.Instance.ForceResume();
    }

    async Awaitable Start()
    {
        player.ResetTo(0f);
        OnWalletChanged();
        player.LaneChanged += OnLaneChanged;
        player.Jumped += OnJumped;
        player.Slid += OnSlid;
        spawner.tutorialOrder = attempt == 0;
        spawner.Begin();
        if (finishGate) finishGate.position = new Vector3(0f, 0f, goalDistance);
        speed = startSpeed;
        LifecycleGuard.CanPause = true;
        if (hud) hud.ShowHint(attempt == 0);

        // Countdown with Awaitable. Counts scaled time so a pause freezes it too.
        try
        {
            float left = countdownSeconds;
            while (left > 0f)
            {
                if (hud) hud.SetCountdown(Mathf.CeilToInt(left));
                await Awaitable.NextFrameAsync(destroyCancellationToken);
                left -= Time.deltaTime;
            }
        }
        catch (OperationCanceledException) { return; }

        if (hud) hud.SetCountdown(0);
        startTime = Time.time;
        attempt++;
        SetState(GameState.Playing);
    }

    void OnWalletChanged()
    {
        if (player && Wallet.Instance) player.ApplyUpgradeLevel(Wallet.Instance.Level);
        else if (player) player.ApplyUpgradeLevel(0);
    }

    void OnLaneChanged()
    {
        if (fx) fx.Lane();
        if (hud) hud.ShowHint(false);
    }

    void OnJumped() { if (fx) fx.Jump(); if (hud) hud.ShowHint(false); }
    void OnSlid()   { if (fx) fx.Slide(); if (hud) hud.ShowHint(false); }

    void SetState(GameState value)
    {
        if (State == value) return;          // guards double events (Week 6 Lab B tip)
        var previous = State;
        State = value;

        if (player)
        {
            player.AnimPaused(value == GameState.Paused);
            if (value == GameState.Playing) player.AnimRun();
            else if (value == GameState.Lost) player.AnimDeath();
            else if (value == GameState.Won) player.AnimWin();
        }

        int coins = Wallet.Instance ? Wallet.Instance.Coins : 0;
        float t = Time.time - startTime;
        switch (value)
        {
            case GameState.Playing when previous == GameState.Ready:
                Telemetry.Log("level_start", ("level_id", levelId), ("attempt", attempt), ("coins", coins));
                break;
            case GameState.Won:
                Telemetry.Log("level_complete", ("level_id", levelId), ("time_s", t.ToString("F1")),
                    ("coins_earned", coinsEarned), ("score", (int)Distance));
                break;
            case GameState.Lost:
                Telemetry.Log("level_fail", ("level_id", levelId), ("time_s", t.ToString("F1")),
                    ("cause", failCause), ("coins_earned", coinsEarned), ("score", (int)Distance),
                    ("lane", player ? player.Lane : 0), ("x", player ? player.X.ToString("F2") : "0"),
                    ("hit_x", failX.ToString("F2")));
                break;
        }
        StateChanged?.Invoke(value);
    }

    string failCause = "block";
    float failX;

    void Update()
    {
        if (State != GameState.Playing) return;

        float dt = Time.deltaTime;
        speed = Mathf.Min(maxSpeed, speed + acceleration * dt);
        player.Step(dt, speed);

        float difficulty = Mathf.Clamp01(Distance / goalDistance);
        int dodged = spawner.Step(player.Z, difficulty);
        if (dodged > 0)
        {
            int coins = dodged * coinsPerDodge;
            coinsEarned += coins;
            if (Wallet.Instance) Wallet.Instance.Earn(coins);
            if (fx) fx.Coins(coins);
        }

        var hit = spawner.Hit(player.X, player.Z, player.HalfWidth, player.HalfDepth, player.Bottom, player.Top);
        if (hit != null)
        {
            failX = hit.position.x;
            Crash(hit.name);   // "block", "hurdle" or "bar"
            return;
        }

        int d = (int)Distance;
        if (d != lastDistance)
        {
            lastDistance = d;
            if (hud) hud.SetDistance(d, (int)goalDistance);
        }

        if (Distance >= goalDistance) Finish();
    }

    void Crash(string cause)
    {
        failCause = cause;
        if (fx) fx.Crash();
        SetState(GameState.Lost);
        _ = EndRunAsync(false);
    }

    void Finish()
    {
        coinsEarned += winBonus;
        if (Wallet.Instance) Wallet.Instance.Earn(winBonus);
        if (fx) fx.Win();
        SetState(GameState.Won);
        _ = EndRunAsync(true);
    }

    async Awaitable EndRunAsync(bool won)
    {
        LifecycleGuard.CanPause = false;
        int distance = Mathf.Min((int)Distance, (int)goalDistance);
        int best = GameSettings.BestScore;
        RunResult.Won = won;
        RunResult.Distance = distance;
        RunResult.CoinsEarned = coinsEarned;
        RunResult.NewBest = distance > best;
        RunResult.Best = Mathf.Max(best, distance);
        if (RunResult.NewBest) GameSettings.BestScore = distance;
        if (Wallet.Instance) WalletSave.Save(Wallet.Instance, flush: true);

        try { await Awaitable.WaitForSecondsAsync(1.0f, destroyCancellationToken); }
        catch (OperationCanceledException) { return; }
        if (SceneLoader.Instance) _ = SceneLoader.Instance.Load("Result", Application.exitCancellationToken);
    }

    void OnPausedChanged(bool paused)
    {
        if (paused && (State == GameState.Playing || State == GameState.Ready))
        {
            stateBeforePause = State;
            SetState(GameState.Paused);
        }
        else if (!paused && State == GameState.Paused)
        {
            SetState(stateBeforePause);
        }
    }

    // Android back / on-screen pause button.
    public bool HandleBack()
    {
        if (State == GameState.Won || State == GameState.Lost) return true;   // ignore while ending
        TogglePause();
        return true;
    }

    public void TogglePause()
    {
        var guard = LifecycleGuard.Instance;
        if (guard == null) return;
        guard.SetPaused(!LifecycleGuard.IsPaused);
    }

    public void QuitToMenu()
    {
        if (State == GameState.Playing || State == GameState.Paused || State == GameState.Ready)
        {
            failCause = "quit";
            SetState(GameState.Lost);
        }
        LifecycleGuard.CanPause = false;
        if (Wallet.Instance) WalletSave.Save(Wallet.Instance, flush: true);
        if (SceneLoader.Instance) _ = SceneLoader.Instance.Load("Menu", Application.exitCancellationToken);
    }
}
