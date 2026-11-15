using System.Collections.Generic;
using UnityEngine;

// Week 5 Lab A, Part C, adapted for a runner: the "enemies" are road pieces.
// Prewarm in Awake, Spawn pops from a Stack, Release deactivates and pushes back.
// After prewarm the hierarchy under this object never grows.
public class ChunkPool : MonoBehaviour
{
    [SerializeField] Chunk[] prefabs;
    [SerializeField] int prewarmPerType = 4;

    Stack<Chunk>[] free;

    public int TypeCount => prefabs.Length;

    void Awake()
    {
        free = new Stack<Chunk>[prefabs.Length];
        for (int t = 0; t < prefabs.Length; t++)
        {
            free[t] = new Stack<Chunk>(prewarmPerType + 2);
            for (int i = 0; i < prewarmPerType; i++) free[t].Push(Create(t));
        }
    }

    Chunk Create(int type)
    {
        var c = Instantiate(prefabs[type], transform);
        c.typeIndex = type;
        c.pool = this;
        c.gameObject.SetActive(false);
        return c;
    }

    public Chunk Spawn(int type, float z, bool mirror)
    {
        var c = free[type].Count > 0 ? free[type].Pop() : Create(type);
        c.Activate(z, mirror);
        c.gameObject.SetActive(true);
        return c;
    }

    public void Release(Chunk c)
    {
        c.gameObject.SetActive(false);
        free[c.typeIndex].Push(c);
    }
}
