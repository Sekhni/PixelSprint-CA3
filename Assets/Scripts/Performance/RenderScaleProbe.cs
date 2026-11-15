using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Week 3 Lab A. Halve the render scale. Frame time drops a lot: GPU-bound.
// Frame time barely moves: CPU-bound. The Probe button only shows in Development Builds.
public class RenderScaleProbe : MonoBehaviour
{
    [Range(0.3f, 1f)] public float lowScale = 0.5f;
    [SerializeField] GameObject probeButton;

    UniversalRenderPipelineAsset _urp;
    float _full;
    bool _low;

    void Start()
    {
        if (probeButton) probeButton.SetActive(Debug.isDebugBuild);
    }

    public void Toggle()                  // bound to the debug button
    {
        _urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (_urp == null) { Debug.Log("[Probe] active pipeline is not URP"); return; }
        if (!_low) { _full = _urp.renderScale; _urp.renderScale = lowScale; }
        else _urp.renderScale = _full;
        _low = !_low;
        Debug.Log($"[Probe] renderScale = {_urp.renderScale}");
    }

#if UNITY_EDITOR
    void OnDestroy() { if (_low && _urp) _urp.renderScale = _full; }   // do not leave the asset changed
#endif
}
