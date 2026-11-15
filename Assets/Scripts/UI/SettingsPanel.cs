using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Settings: vibration (optional, CA2 guardrail), text size and reduce motion (accessibility),
// performance overlay (thermal soak evidence).
public class SettingsPanel : MonoBehaviour
{
    [SerializeField] Toggle hapticsToggle;
    [SerializeField] Toggle reduceMotionToggle;
    [SerializeField] Toggle overlayToggle;
    [SerializeField] TMP_Text textSizeLabel;

    void OnEnable() => Sync();

    void Sync()
    {
        if (hapticsToggle) hapticsToggle.SetIsOnWithoutNotify(Haptics.Enabled);
        if (reduceMotionToggle) reduceMotionToggle.SetIsOnWithoutNotify(GameSettings.ReduceMotion);
        if (overlayToggle) overlayToggle.SetIsOnWithoutNotify(GameSettings.ShowOverlay);
        RefreshTextSize();
    }

    public void SetHaptics(bool on) { Haptics.Enabled = on; if (on) Haptics.Pulse(); }
    public void SetReduceMotion(bool on) => GameSettings.ReduceMotion = on;
    public void SetOverlay(bool on) => GameSettings.ShowOverlay = on;

    public void SetTextSmall()  { TextScale.Factor = 0.85f; RefreshTextSize(); }
    public void SetTextNormal() { TextScale.Factor = 1.0f;  RefreshTextSize(); }
    public void SetTextLarge()  { TextScale.Factor = 1.25f; RefreshTextSize(); }

    void RefreshTextSize()
    {
        if (!textSizeLabel) return;
        float f = TextScale.Factor;
        textSizeLabel.text = f < 0.95f ? "Text size: Small" : f > 1.1f ? "Text size: Large" : "Text size: Normal";
    }

    public void OpenAbout() { if (AppUI.Instance) AppUI.Instance.OpenAbout(); }
    public void Close() => MenuStack.Pop();
}
