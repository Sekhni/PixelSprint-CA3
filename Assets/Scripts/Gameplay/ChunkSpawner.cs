using UnityEngine;

// Keeps a fixed number of chunks ahead of the player and recycles the ones behind.
// Chunk 0 in the pool is the empty "breather" piece; later pieces are harder.
public class ChunkSpawner : MonoBehaviour
{
    [SerializeField] ChunkPool pool;
    [SerializeField] int chunksAhead = 7;
    [SerializeField] float chunkLength = 20f;
    [SerializeField] int emptyChunksAtStart = 2;

    const int Capacity = 16;
    readonly Chunk[] active = new Chunk[Capacity];
    int head, count;
    float nextZ;
    int spawnedPatterns;
    int sinceBreather;      // obstacle pieces since the last empty piece

    public void Begin()
    {
        nextZ = -chunkLength;
        for (int i = 0; i < emptyChunksAtStart + 1; i++) SpawnNext(0);
        while (count < chunksAhead) SpawnNext(PickType(0f));
    }

    void SpawnNext(int type)
    {
        bool mirror = Random.value < 0.5f;
        var c = pool.Spawn(type, nextZ, mirror);
        active[(head + count) % Capacity] = c;
        count++;
        nextZ += chunkLength;
        if (type != 0) { spawnedPatterns++; sinceBreather++; }
        else sinceBreather = 0;
    }

    // On the first run the first three pieces teach one move each: dodge, jump, slide.
    public bool tutorialOrder;

    // difficulty01: 0 at the start line, 1 at the goal.
    // 0 empty, 1 block, 2 hurdle, 3 bar, 4 zigzag, 5 combo
    int PickType(float difficulty01)
    {
        int n = pool.TypeCount;
        if (n <= 1) return 0;
        if (tutorialOrder && spawnedPatterns < 3) return Mathf.Min(spawnedPatterns + 1, n - 1);
        // One empty piece after every 6 obstacle pieces, in the first 70% of the run.
        // (Bug fix: this used spawnedPatterns % 6, which never changes on an empty piece,
        // so after the 6th obstacle every piece came out empty.)
        if (sinceBreather >= 6 && difficulty01 < 0.7f) return 0;
        float r = Random.value;
        int k;
        if (difficulty01 < 0.25f)     k = r < 0.4f ? 1 : r < 0.7f ? 2 : 3;
        else if (difficulty01 < 0.6f) k = r < 0.25f ? 1 : r < 0.45f ? 2 : r < 0.65f ? 3 : r < 0.9f ? 4 : 5;
        else                          k = r < 0.15f ? 2 : r < 0.3f ? 3 : r < 0.6f ? 4 : 5;
        return Mathf.Min(k, n - 1);
    }

    // Called once per frame by GameManager. Returns coins-worthy dodges this frame.
    public int Step(float playerZ, float difficulty01)
    {
        int dodged = 0;
        for (int i = 0; i < count; i++)
            dodged += active[(head + i) % Capacity].CountNewlyPassed(playerZ);

        while (count > 0 && active[head].EndZ < playerZ - 10f)
        {
            active[head].Despawn();
            active[head] = null;
            head = (head + 1) % Capacity;
            count--;
        }
        while (count < chunksAhead) SpawnNext(PickType(difficulty01));
        return dodged;
    }

    public Transform Hit(float px, float pz, float halfW, float halfD, float bottom, float top)
    {
        for (int i = 0; i < count; i++)
        {
            var c = active[(head + i) % Capacity];
            if (pz + halfD < c.StartZ || pz - halfD > c.EndZ) continue;
            var t = c.Hit(px, pz, halfW, halfD, bottom, top);
            if (t != null) return t;
        }
        return null;
    }
}
