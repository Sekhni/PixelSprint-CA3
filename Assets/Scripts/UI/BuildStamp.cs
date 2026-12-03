using TMPro;
using UnityEngine;

// About / Build Info screen: game title, version, build date, device.
// The build date is written into Resources/BuildInfo.txt by Editor/BuildInfoWriter.cs on every build.
public class BuildStamp : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    // First 8 characters of Application.buildGUID; changes with every build.
    public static string BuildId
    {
        get
        {
            var g = Application.buildGUID;
            return string.IsNullOrEmpty(g) ? "editor" : g.Substring(0, Mathf.Min(8, g.Length));
        }
    }

    public static string BuildDate
    {
        get
        {
            var info = Resources.Load<TextAsset>("BuildInfo");
            return info ? info.text.Trim() : "not built yet (Editor)";
        }
    }

    void OnEnable()
    {
        if (!label) return;
        double hz = Screen.currentResolution.refreshRateRatio.value;
        label.text =
            $"<b>{Application.productName}</b>\n" +
            $"Version {Application.version} (build {BuildId})\n" +
            $"Built {BuildDate}\n\n" +
            $"Device: {SystemInfo.deviceModel}\n" +
            $"{SystemInfo.operatingSystem}\n" +
            $"GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType})\n" +
            $"RAM {SystemInfo.systemMemorySize} MB | {Screen.width}x{Screen.height} | {hz:0} Hz\n" +
            $"Tier {DeviceTier.CurrentName} | thermal step {ThermalScaler.Step}";
    }
}
