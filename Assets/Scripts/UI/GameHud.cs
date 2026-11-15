using TMPro;
using UnityEngine;

// In-run HUD. Labels update only when their value changes, with SetText format
// arguments, so steady play allocates nothing (Week 3 Lab B / Week 6 Lab A).
public class GameHud : MonoBehaviour
{
    [SerializeField] TMP_Text distanceLabel;
    [SerializeField] TMP_Text coinsLabel;
    [SerializeField] TMP_Text countdownLabel;
    [SerializeField] GameObject hint;

    void OnEnable()
    {
        if (Wallet.Instance) { Wallet.Instance.Changed += RefreshCoins; RefreshCoins(); }
    }

    void OnDisable()
    {
        if (Wallet.Instance) Wallet.Instance.Changed -= RefreshCoins;
    }

    void RefreshCoins()
    {
        if (coinsLabel && Wallet.Instance) coinsLabel.SetText("{0}", (float)Wallet.Instance.Coins);
    }

    public void SetDistance(int metres, int goal)
    {
        if (distanceLabel) distanceLabel.SetText("{0} / {1} m", (float)metres, (float)goal);
    }

    public void SetCountdown(int value)
    {
        if (!countdownLabel) return;
        countdownLabel.enabled = value > 0;
        if (value > 0) countdownLabel.SetText("{0}", (float)value);
    }

    public void ShowHint(bool show)
    {
        if (hint && hint.activeSelf != show) hint.SetActive(show);
    }

    public void OnPausePressed()
    {
        if (GameManager.Instance) GameManager.Instance.TogglePause();
    }
}
