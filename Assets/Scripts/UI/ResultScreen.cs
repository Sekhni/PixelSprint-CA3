using TMPro;
using UnityEngine;

public class ResultScreen : MonoBehaviour
{
    [SerializeField] TMP_Text titleLabel;
    [SerializeField] TMP_Text scoreLabel;
    [SerializeField] TMP_Text bestLabel;
    [SerializeField] TMP_Text coinsLabel;

    void OnEnable()
    {
        if (titleLabel) titleLabel.text = RunResult.Won ? "Sprint cleared!" : "Crashed!";
        if (scoreLabel) scoreLabel.SetText("{0} m", (float)RunResult.Distance);
        if (bestLabel) bestLabel.text = RunResult.NewBest ? $"New best: {RunResult.Best} m" : $"Best: {RunResult.Best} m";
        if (coinsLabel) coinsLabel.SetText("+{0} coins this run", (float)RunResult.CoinsEarned);
    }

    public void OnRetry()
    {
        if (SceneLoader.Instance) _ = SceneLoader.Instance.Load("Game", Application.exitCancellationToken);
    }

    public void OnMenu()
    {
        if (SceneLoader.Instance) _ = SceneLoader.Instance.Load("Menu", Application.exitCancellationToken);
    }
}
