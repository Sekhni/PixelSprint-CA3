using UnityEngine;

// References to the persistent panels on the App canvas (Boot scene),
// so scene-level buttons can open them without Find.
public class AppUI : MonoBehaviour
{
    public static AppUI Instance { get; private set; }

    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject aboutPanel;

    void Awake()
    {
        Instance = this;
        if (pausePanel) pausePanel.SetActive(false);
        if (settingsPanel) settingsPanel.SetActive(false);
        if (aboutPanel) aboutPanel.SetActive(false);
    }

    public void OpenSettings() => MenuStack.Push(settingsPanel);
    public void OpenAbout() => MenuStack.Push(aboutPanel);
    public void CloseTop() => MenuStack.Pop();
}
