using UnityEngine;

// Week 2 Lab B, Part B. One meaningful event only: the crash.
public static class Haptics
{
    const string Key = "haptics";

    public static bool Enabled
    {
        get => PlayerPrefs.GetInt(Key, 1) == 1;
        set { PlayerPrefs.SetInt(Key, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static void Pulse()
    {
        if (!Enabled) return;
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();   // one fixed pulse; no duration or intensity control
#endif
    }
}
