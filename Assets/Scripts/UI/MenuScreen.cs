using TMPro;
using UnityEngine;

public class MenuScreen : MonoBehaviour
{
    [SerializeField] TMP_Text bestLabel;

    void OnEnable()
    {
        if (bestLabel) bestLabel.SetText("Best {0} m", (float)GameSettings.BestScore);
    }

    public void OnPlay()
    {
        if (SceneLoader.Instance) _ = SceneLoader.Instance.Load("Game", Application.exitCancellationToken);
    }

    public void OnSettings() { if (AppUI.Instance) AppUI.Instance.OpenSettings(); }
}
