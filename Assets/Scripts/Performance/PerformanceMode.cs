using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Week 7 Lab A. Balanced / High FPS toggle, stored in PlayerPrefs ("perf_mode").
// Balanced: the tier's frame rate and render scale. High FPS: 120 fps cap, render scale 0.8.
[DefaultExecutionOrder(-50)]
public class PerformanceMode : MonoBehaviour
{
    public enum PerfMode { Balanced = 0, HighFps = 1 }
    const string Key = "perf_mode";

    public static PerformanceMode Instance { get; private set; }
    public static PerfMode Current { get; private set; }

    UniversalRenderPipelineAsset urp;
    float tierScale = 1f;

    void Awake()
    {
        Instance = this;
        urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urp) tierScale = urp.renderScale;      // DeviceTier ran first and picked the asset
        Apply((PerfMode)PlayerPrefs.GetInt(Key, 0));
    }

    public void Apply(PerfMode mode)
    {
        Current = mode;
        PlayerPrefs.SetInt(Key, (int)mode);
        PlayerPrefs.Save();

        bool high = mode == PerfMode.HighFps;
        Application.targetFrameRate = high ? 120 : DeviceTier.FrameRate;
        if (urp) urp.renderScale = high ? Mathf.Min(0.8f, tierScale) : tierScale;
        Debug.Log($"[perf] perf_mode={mode} high={high} fps={Application.targetFrameRate} " +
                  $"scale={(urp ? urp.renderScale : -1f):0.00}");
    }

    public void SetHighFps(bool on) => Apply(on ? PerfMode.HighFps : PerfMode.Balanced);

#if UNITY_EDITOR
    // Setting renderScale edits the asset file in the Editor; put it back on exit.
    void OnDestroy() { if (urp) urp.renderScale = tierScale; }
#endif
}
