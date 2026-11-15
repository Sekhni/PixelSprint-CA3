using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;

// Defines PIXELSPRINT_AP only when the Adaptive Performance API the Week 7 lab uses is
// present, so AdaptiveBootstrap compiles with or without the package/provider installed.
[InitializeOnLoad]
static class AdaptivePerformanceDefine
{
    const string Define = "PIXELSPRINT_AP";

    static AdaptivePerformanceDefine() => EditorApplication.delayCall += Check;

    static void Check()
    {
        bool ok = HasApi();
        foreach (var target in new[] { NamedBuildTarget.Android, NamedBuildTarget.Standalone })
        {
            PlayerSettings.GetScriptingDefineSymbols(target, out string[] defs);
            var list = new List<string>(defs);
            bool has = list.Contains(Define);
            if (ok == has) continue;
            if (ok) list.Add(Define); else list.Remove(Define);
            PlayerSettings.SetScriptingDefineSymbols(target, list.ToArray());
            UnityEngine.Debug.Log($"[setup] {(ok ? "added" : "removed")} {Define} for {target.TargetName}");
        }
    }

#pragma warning disable UAC0005 // read-only type lookup at editor start-up, nothing is kept
    static Type Find(string name)
    {
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = a.GetType(name, false);
            if (t != null) return t;
        }
        return null;
    }
#pragma warning restore UAC0005

    static bool Has(Type t, string member, bool isStatic = false)
    {
        var flags = BindingFlags.Public | (isStatic ? BindingFlags.Static : BindingFlags.Instance);
        return t.GetProperty(member, flags) != null || t.GetField(member, flags) != null || t.GetEvent(member, flags) != null;
    }

    static bool HasApi()
    {
        const string ns = "UnityEngine.AdaptivePerformance.";
        var holder = Find(ns + "Holder");
        var iap = Find(ns + "IAdaptivePerformance");
        var thermal = Find(ns + "IThermalStatus");
        var perf = Find(ns + "IPerformanceStatus");
        var metrics = Find(ns + "ThermalMetrics");
        var args = Find(ns + "PerformanceBottleneckChangeEventArgs");
        if (holder == null || iap == null || thermal == null || perf == null || metrics == null || args == null)
            return false;
        return Has(holder, "Instance", true)
            && Has(iap, "Active") && Has(iap, "ThermalStatus") && Has(iap, "PerformanceStatus")
            && Has(thermal, "ThermalEvent") && Has(thermal, "ThermalMetrics")
            && Has(perf, "PerformanceBottleneckChangeEvent")
            && Has(metrics, "WarningLevel") && Has(metrics, "TemperatureLevel") && Has(metrics, "TemperatureTrend")
            && Has(args, "PerformanceBottleneck");
    }
}
