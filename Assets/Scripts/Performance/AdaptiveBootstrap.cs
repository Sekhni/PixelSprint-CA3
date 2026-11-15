using UnityEngine;
#if PIXELSPRINT_AP
using UnityEngine.AdaptivePerformance;
#endif

// Week 7 Lab A. Logs Adaptive Performance thermal and bottleneck events as [AP] lines.
// PIXELSPRINT_AP is defined automatically by Editor/AdaptivePerformanceDefine.cs when the
// Adaptive Performance API is present, so the project still compiles without it.
public class AdaptiveBootstrap : MonoBehaviour
{
    public static bool Active { get; private set; }
    public static string Warning { get; private set; } = "AP inactive";
    public static float Level { get; private set; } = -1f;
    public static float Trend { get; private set; }

#if PIXELSPRINT_AP
    IAdaptivePerformance ap;

    void Start()
    {
        ap = Holder.Instance;
        if (ap == null || !ap.Active)
        {
            Debug.Log("[AP] provider inactive on this device");
            return;
        }
        Active = true;
        ap.ThermalStatus.ThermalEvent += OnThermal;
        ap.PerformanceStatus.PerformanceBottleneckChangeEvent += OnBottleneck;
        var m = ap.ThermalStatus.ThermalMetrics;
        Store(m);
        Debug.Log($"[AP] active warning={m.WarningLevel} level={m.TemperatureLevel:0.00}");
    }

    void OnDestroy()
    {
        if (ap == null || !Active) return;
        ap.ThermalStatus.ThermalEvent -= OnThermal;
        ap.PerformanceStatus.PerformanceBottleneckChangeEvent -= OnBottleneck;
    }

    void OnThermal(ThermalMetrics m)
    {
        Store(m);
        Debug.Log($"[AP] thermal warning={m.WarningLevel} " +
                  $"level={m.TemperatureLevel:0.00} trend={m.TemperatureTrend:0.00}");
    }

    void OnBottleneck(PerformanceBottleneckChangeEventArgs e)
    {
        Debug.Log($"[AP] bottleneck={e.PerformanceBottleneck}");
    }

    static void Store(ThermalMetrics m)
    {
        Warning = m.WarningLevel.ToString();
        Level = m.TemperatureLevel;
        Trend = m.TemperatureTrend;
    }
#else
    void Start() => Debug.Log("[AP] Adaptive Performance API not available in this build");
#endif
}
