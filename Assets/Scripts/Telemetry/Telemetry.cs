using System.IO;
using UnityEngine;

// Week 6 Lab B. Local only: logcat + telemetry.log in persistentDataPath. No SDK.
// Never call from Update: building the line allocates (fine per event, wrong per frame).
public static class Telemetry
{
    static readonly string session = System.Guid.NewGuid().ToString("N").Substring(0, 8);
    static string path;

    static string FilePath => path ??= Path.Combine(Application.persistentDataPath, "telemetry.log");

    public static void Log(string ev, params (string k, object v)[] p)
    {
        var sb = new System.Text.StringBuilder(128);
        sb.Append(Time.realtimeSinceStartup.ToString("F2"))
          .Append(' ').Append(session).Append(' ').Append(ev);
        foreach (var (k, v) in p)
            sb.Append(' ').Append(k).Append('=').Append(v);
        var line = sb.ToString();
        Debug.Log("[telemetry] " + line);
        try { File.AppendAllText(FilePath, line + "\n"); }
        catch (IOException e) { Debug.LogWarning("[telemetry] write failed: " + e.Message); }
    }
}
