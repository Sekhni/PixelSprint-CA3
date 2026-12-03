using System;
using Unity.Profiling;
using UnityEngine;

// Week 3 Lab B, Week 11 Lab B. Development Build only (Week 12 Lab A: off in release).
// Every 600 frames it logs one "FT" line:
//   avg and p99 frame time, GC bytes allocated per frame, GC collections, memory in use.
// "GC Allocated In Frame" only works in a Development Build; in a Release build it prints n/a.
// The per-frame work allocates nothing (reused buffers); only the log line every 10 s allocates.
public class FrameTimeSampler : MonoBehaviour
{
    const int N = 600;                 // 10 s at 60 fps
    readonly float[] _ms = new float[N];
    readonly float[] _sorted = new float[N];
    int _i;
    long _gcBytes;
    int _gcCount;

    ProfilerRecorder _gcAlloc, _sysMem, _gcUsed;

    void Awake() => enabled = Debug.isDebugBuild;   // release build: sampler off

    void OnEnable()
    {
        _gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        _sysMem  = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
        _gcUsed  = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");
        _gcCount = GC.CollectionCount(0);
    }

    void OnDisable()
    {
        if (_gcAlloc.Valid) _gcAlloc.Dispose();
        if (_sysMem.Valid) _sysMem.Dispose();
        if (_gcUsed.Valid) _gcUsed.Dispose();
    }

    void Update()
    {
        _ms[_i++] = Time.unscaledDeltaTime * 1000f;
        if (_gcAlloc.Valid) _gcBytes += _gcAlloc.LastValue;
        if (_i < N) return;
        _i = 0;
        Array.Copy(_ms, _sorted, N);
        Array.Sort(_sorted);           // reused buffer, no garbage
        float sum = 0f;
        for (int k = 0; k < N; k++) sum += _sorted[k];
        float p99 = _sorted[Mathf.FloorToInt(0.99f * (N - 1))];

        int gcNow = GC.CollectionCount(0);
        string alloc = _gcAlloc.Valid ? $"{_gcBytes / N} B/frame" : "n/a";
        float sysMb = _sysMem.Valid ? _sysMem.LastValue / (1024f * 1024f) : -1f;
        float heapMb = _gcUsed.Valid ? _gcUsed.LastValue / (1024f * 1024f) : -1f;

        Debug.Log($"FT avg {sum / N:F2} ms p99 {p99:F2} ms  gc {alloc}  " +
                  $"collections {gcNow - _gcCount}  mem {sysMb:F0} MB  heap {heapMb:F1} MB  " +
                  $"thermalStep {ThermalScaler.Step}");
        _gcBytes = 0;
        _gcCount = gcNow;
    }
}
