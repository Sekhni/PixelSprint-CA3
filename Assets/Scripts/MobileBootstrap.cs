using UnityEngine;

// Week 1: keeps the screen awake and prints the [Boot] line.
// The frame rate is set by DeviceTier.
[DefaultExecutionOrder(-200)]
public class MobileBootstrap : MonoBehaviour
{
    void Awake()
    {
        // Keep the screen on while the game is in the foreground.
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Debug.Log($"[Boot] {SystemInfo.deviceModel} | " +
                  $"{SystemInfo.operatingSystem} | " +
                  $"{SystemInfo.graphicsDeviceType} | " +
                  $"{Screen.width}x{Screen.height} @ {Screen.dpi} dpi");
    }
}