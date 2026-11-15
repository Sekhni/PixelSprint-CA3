using TMPro;
using UnityEngine;

// About screen: build version and device model, for the CA2 on-device screenshot.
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

    void OnEnable()
    {
        if (!label) return;
        double hz = Screen.currentResolution.refreshRateRatio.value;
        label.text =
            $"Pixel Sprint v{Application.version} ({BuildId})\n" +
            $"{SystemInfo.deviceModel}\n" +
            $"{SystemInfo.operatingSystem}\n" +
            $"SoC/GPU: {SystemInfo.processorType} / {SystemInfo.graphicsDeviceName}\n" +
            $"RAM {SystemInfo.systemMemorySize} MB | {Screen.width}x{Screen.height} | {hz:0} Hz\n" +
            $"Tier {DeviceTier.CurrentName} | {SystemInfo.graphicsDeviceType}";
    }
}
