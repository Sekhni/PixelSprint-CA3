using UnityEngine;

// Week 9 Lab A (CA2 device-tier presets). Picks Low / Mid / High at start-up from RAM and CPU cores.
[DefaultExecutionOrder(-100)]
public class DeviceTier : MonoBehaviour
{
    public enum Tier { Low = 0, Mid = 1, High = 2 }

    public static Tier Current { get; private set; } = Tier.Mid;
    public static string CurrentName => Current.ToString();
    public static int FrameRate => Current == Tier.Low ? 30 : 60;

    void Awake()
    {
        Current = Detect();

        int level = FindLevel(Current.ToString());
        if (level >= 0) QualitySettings.SetQualityLevel(level, true);
        Application.targetFrameRate = FrameRate;
        Shader.globalMaximumLOD = Current == Tier.Low ? 300 : 600;
        Debug.Log($"[tier] tier={Current} ram={SystemInfo.systemMemorySize}MB cores={SystemInfo.processorCount} " +
                  $"quality={(level >= 0 ? QualitySettings.names[level] : "missing")}");
    }

    static Tier Detect()
    {
        int ram = SystemInfo.systemMemorySize;     // MB
        int cores = SystemInfo.processorCount;
        if (ram < 4000 || cores < 6) return Tier.Low;
        if (ram >= 7500 && cores >= 8) return Tier.High;
        return Tier.Mid;
    }

    static int FindLevel(string name)
    {
        var names = QualitySettings.names;
        for (int i = 0; i < names.Length; i++) if (names[i] == name) return i;
        return -1;
    }
}
