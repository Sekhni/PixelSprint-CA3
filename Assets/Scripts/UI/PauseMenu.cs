using UnityEngine;

// Week 2 Lab B, Part A. The panel follows LifecycleGuard.PausedChanged.
// Android back is handled centrally by BackRouter (so a single press is never
// handled twice), which calls GameManager.HandleBack -> TogglePause.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;

    void OnEnable()  { LifecycleGuard.PausedChanged += Show; Show(LifecycleGuard.IsPaused); }
    void OnDisable() { LifecycleGuard.PausedChanged -= Show; }
    void Show(bool paused) { if (panel) panel.SetActive(paused); }

    public void OnResumePressed()
    {
        MenuStack.Clear();
        if (LifecycleGuard.Instance) LifecycleGuard.Instance.SetPaused(false);
    }

    public void OnSettingsPressed()
    {
        if (AppUI.Instance) AppUI.Instance.OpenSettings();
    }

    public void OnMenuPressed()
    {
        if (GameManager.Instance) GameManager.Instance.QuitToMenu();
    }
}
