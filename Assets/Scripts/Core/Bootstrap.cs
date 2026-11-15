using UnityEngine;
using UnityEngine.SceneManagement;

// Week 5 Lab A/B and Week 6 Lab B. Sits on the persistent App object in Boot.
// Frame rate is set by DeviceTier (it runs earlier), so it is not set here.
public class Bootstrap : MonoBehaviour
{
    public static Bootstrap Instance { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Telemetry.Log("session_start",
            ("app_version", Application.version),
            ("build", BuildStamp.BuildId),
            ("device_model", SystemInfo.deviceModel),
            ("android", SystemInfo.operatingSystem),
            ("tier", DeviceTier.CurrentName));
    }

    async Awaitable Start()
    {
        await SceneLoader.Instance.Load("Menu", Application.exitCancellationToken);
    }

#if UNITY_EDITOR
    // Editor convenience: pressing Play in Menu, Game or Result starts from Boot,
    // so the persistent App object (wallet, loader, settings) always exists.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EnsureBoot()
    {
        var active = SceneManager.GetActiveScene().name;
        if (active == "Menu" || active == "Game" || active == "Result")
            SceneManager.LoadScene("Boot");
    }
#endif
}
