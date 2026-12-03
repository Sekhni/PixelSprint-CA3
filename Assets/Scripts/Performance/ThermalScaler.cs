using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// CA3 guardrail: degrade gracefully as the phone heats up. Playability over graphics.
// Step 0 = normal, 1 = render scale 0.85, 2 = render scale 0.7 and 30 fps.
// Two triggers:
//   - Adaptive Performance warning (ThrottlingImminent -> step 1, Throttling -> step 2)
//   - no AP on the device: three 2-second windows in a row that miss the frame budget by 20%
// AP steps come back down when the warning clears. Frame-time steps stay for the session,
// so the game does not keep switching back and forth.
public class ThermalScaler : MonoBehaviour
{
    public static int Step { get; private set; }
    public static float Scale => Scales[Step];
    static readonly float[] Scales = { 1f, 0.85f, 0.7f };

    UniversalRenderPipelineAsset urp;
    float baseScale = 1f;
    float windowTime;
    int windowFrames, slowWindows, frameStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        var go = new GameObject("ThermalScaler");
        DontDestroyOnLoad(go);
        go.AddComponent<ThermalScaler>();
    }

    void Start()
    {
        urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp) baseScale = urp.renderScale;
    }

    void Update()
    {
        windowTime += Time.unscaledDeltaTime;
        windowFrames++;
        if (windowTime < 2f) return;

        float avgMs = windowTime / windowFrames * 1000f;
        windowTime = 0f; windowFrames = 0;

        // Ignore loading screens and the pause menu: they are not gameplay frames.
        bool loading = SceneLoader.IsLoading;
        if (!loading && !LifecycleGuard.IsPaused)
        {
            float budgetMs = 1000f / DeviceTier.FrameRate;
            slowWindows = avgMs > budgetMs * 1.2f ? slowWindows + 1 : 0;
            if (slowWindows >= 3 && frameStep < 2) { frameStep++; slowWindows = 0; }
        }

        int apStep = AdaptiveBootstrap.Warning == "Throttling" ? 2
                   : AdaptiveBootstrap.Warning == "ThrottlingImminent" ? 1 : 0;
        int target = Mathf.Max(apStep, frameStep);
        if (target != Step) Apply(target, avgMs);
    }

    void Apply(int step, float avgMs)
    {
        Step = step;
        if (urp) urp.renderScale = baseScale * Scales[step];
        Application.targetFrameRate = step == 2 ? 30 : DeviceTier.FrameRate;
        Telemetry.Log("thermal_step",
            ("step", step),
            ("render_scale", Scales[step]),
            ("fps_cap", Application.targetFrameRate),
            ("ap_warning", AdaptiveBootstrap.Warning),
            ("avg_ms", avgMs.ToString("F1")));
    }

#if UNITY_EDITOR
    void OnDestroy() { if (urp) urp.renderScale = baseScale; }   // do not leave the asset changed
#endif
}
