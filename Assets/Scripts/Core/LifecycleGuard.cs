using UnityEngine;

// Week 2 Lab B, Part A. Lives on the persistent App object in Boot.
// Home, app switch, incoming call, screen off -> OnApplicationPause(true): save here.
// Notification shade, permission dialog -> OnApplicationFocus(false).
// Pausing only applies while a run is active (GameManager sets CanPause), so the
// menu never freezes behind an invisible pause.
public class LifecycleGuard : MonoBehaviour
{
    public static LifecycleGuard Instance { get; private set; }
    public static bool IsPaused { get; private set; }
    public static bool CanPause { get; set; }
    public static event System.Action<bool> PausedChanged;

    void Awake() => Instance = this;

    void OnApplicationPause(bool paused)
    {
        if (!paused) return;            // resuming is a player choice
        PlayerPrefs.Save();             // wallet, settings and best score
        if (CanPause) SetPaused(true);
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus && CanPause) SetPaused(true);
    }

    public void SetPaused(bool value)   // Resume button passes false
    {
        if (value && !CanPause) return;
        if (IsPaused == value) return;
        IsPaused = value;
        Time.timeScale = value ? 0f : 1f;
        AudioListener.pause = value;
        PausedChanged?.Invoke(value);
    }

    // Called by the scene loader and GameManager when a run ends.
    public void ForceResume()
    {
        CanPause = false;
        if (IsPaused) { IsPaused = false; PausedChanged?.Invoke(false); }
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
