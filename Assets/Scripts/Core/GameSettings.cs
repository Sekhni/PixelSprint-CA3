using UnityEngine;

// Accessibility settings that are not covered by their own class.
public static class GameSettings
{
    const string ReduceMotionKey = "reduce_motion";
    const string OverlayKey = "show_overlay";

    public static event System.Action Changed;

    public static bool ReduceMotion
    {
        get => PlayerPrefs.GetInt(ReduceMotionKey, 0) == 1;
        set { PlayerPrefs.SetInt(ReduceMotionKey, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
    }

    // Performance overlay (frame time + thermal). On by default until CA3.
    public static bool ShowOverlay
    {
        get => PlayerPrefs.GetInt(OverlayKey, 1) == 1;
        set { PlayerPrefs.SetInt(OverlayKey, value ? 1 : 0); PlayerPrefs.Save(); Changed?.Invoke(); }
    }

    public const string BestScoreKey = "best_score";
    public static int BestScore
    {
        get => PlayerPrefs.GetInt(BestScoreKey, 0);
        set { PlayerPrefs.SetInt(BestScoreKey, value); PlayerPrefs.Save(); }
    }
}
