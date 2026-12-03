using TMPro;
using UnityEngine;

// Week 7 Lab B. Frame time + Adaptive Performance thermal metrics on the phone.
// Updates 4 times a second with SetText format arguments (no per-frame garbage).
public class ThermalOverlay : MonoBehaviour
{
    [SerializeField] TMP_Text label;      // numbers
    [SerializeField] TMP_Text status;     // mode, tier, warning (text changes rarely)

    float acc, timer;
    int frames;
    string lastWarning;
    int lastStep = -1;

    void OnEnable()  { GameSettings.Changed += ApplyVisibility; ApplyVisibility(); }
    void OnDisable() { GameSettings.Changed -= ApplyVisibility; }

    void ApplyVisibility()
    {
        bool show = GameSettings.ShowOverlay;
        if (label) label.enabled = show;
        if (status) status.enabled = show;
    }

    void Update()
    {
        acc += Time.unscaledDeltaTime;
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < 0.25f || !GameSettings.ShowOverlay) return;

        float ms = acc / frames * 1000f;
        if (label) label.SetText("{0:1} ms  {1:0} fps\ntemp {2:2} trend {3:2}",
            ms, 1000f / ms, AdaptiveBootstrap.Level, AdaptiveBootstrap.Trend);
        acc = 0f; frames = 0; timer = 0f;

        if (status && (lastWarning != AdaptiveBootstrap.Warning || lastStep != ThermalScaler.Step))
        {
            lastWarning = AdaptiveBootstrap.Warning;
            lastStep = ThermalScaler.Step;
            status.text = $"{lastWarning} | tier {DeviceTier.CurrentName} | scale {ThermalScaler.Scale:0.00}";
        }
    }
}
