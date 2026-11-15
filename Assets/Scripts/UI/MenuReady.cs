using UnityEngine;

// Week 5 Lab B, Part D. Logs time-to-interactive once, on the first Update of Menu.
public class MenuReady : MonoBehaviour
{
    static bool logged;

    void Update()
    {
        if (logged) { enabled = false; return; }
        logged = true;
        Debug.Log($"[perf] interactive {Time.realtimeSinceStartup:F2}s");
        enabled = false;
    }
}
