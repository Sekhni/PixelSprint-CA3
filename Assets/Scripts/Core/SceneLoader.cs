using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Week 5 Lab B. Persistent loader with a loading screen that never hangs.
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }
    public static bool IsLoading { get; private set; }

    [SerializeField] Slider bar;
    [SerializeField] GameObject loadingScreen;

    void Awake()
    {
        Instance = this;
        if (loadingScreen) loadingScreen.SetActive(false);
    }

    public async Awaitable Load(string scene, CancellationToken ct)
    {
        if (IsLoading) return;
        IsLoading = true;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            MenuStack.Clear();
            if (LifecycleGuard.Instance) LifecycleGuard.Instance.ForceResume();
            if (loadingScreen) loadingScreen.SetActive(true);
            if (bar) bar.value = 0f;

            var op = SceneManager.LoadSceneAsync(scene);
            op.allowSceneActivation = false;   // progress now stops at 0.9
            while (op.progress < 0.9f)         // NOT while (!op.isDone): that hangs forever
            {
                if (bar) bar.value = op.progress / 0.9f;
                await Awaitable.NextFrameAsync(ct);
            }
            if (bar) bar.value = 1f;
            op.allowSceneActivation = true;
            await op;                          // completes on activation
            Debug.Log($"[perf] scene {scene} loaded in {sw.ElapsedMilliseconds} ms");
        }
        finally
        {
            if (loadingScreen) loadingScreen.SetActive(false);
            IsLoading = false;
        }
    }
}
