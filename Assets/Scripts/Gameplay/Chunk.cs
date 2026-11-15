using UnityEngine;

// One road piece. Obstacles are children placed by the editor builder; at spawn the
// chunk may be mirrored (left/right swapped), so the same piece can block either lane.
// OnEnable-style reset happens in Activate, which is where pooled state is cleared.
public class Chunk : MonoBehaviour
{
    public float length = 20f;
    public Transform[] obstacles = new Transform[0];

    [HideInInspector] public int typeIndex;
    [HideInInspector] public ChunkPool pool;

    float[] baseX;
    bool[] passed;

    public float StartZ => transform.position.z;
    public float EndZ => transform.position.z + length;

    void Awake()
    {
        baseX = new float[obstacles.Length];
        passed = new bool[obstacles.Length];
        for (int i = 0; i < obstacles.Length; i++) baseX[i] = obstacles[i].localPosition.x;
    }

    public void Activate(float z, bool mirror)
    {
        transform.position = new Vector3(0f, 0f, z);
        for (int i = 0; i < obstacles.Length; i++)
        {
            var p = obstacles[i].localPosition;
            p.x = mirror ? -baseX[i] : baseX[i];
            obstacles[i].localPosition = p;
            passed[i] = false;
        }
    }

    // Box overlap test in x, y and z; no physics. Returns the obstacle hit, or null.
    // Obstacle names are "block", "hurdle" or "bar" and are used as the telemetry cause.
    public Transform Hit(float px, float pz, float halfW, float halfD, float bottom, float top)
    {
        for (int i = 0; i < obstacles.Length; i++)
        {
            var t = obstacles[i];
            Vector3 c = t.position;
            Vector3 s = t.localScale;
            if (Mathf.Abs(px - c.x) < halfW + s.x * 0.5f &&
                Mathf.Abs(pz - c.z) < halfD + s.z * 0.5f &&
                bottom < c.y + s.y * 0.5f && top > c.y - s.y * 0.5f)
                return t;
        }
        return null;
    }

    // Counts obstacles the player has fully passed since the last call.
    public int CountNewlyPassed(float pz)
    {
        int n = 0;
        for (int i = 0; i < obstacles.Length; i++)
        {
            if (passed[i]) continue;
            var t = obstacles[i];
            if (t.position.z + t.localScale.z * 0.5f < pz - 0.5f) { passed[i] = true; n++; }
        }
        return n;
    }

    public void Despawn() => pool.Release(this);
}
