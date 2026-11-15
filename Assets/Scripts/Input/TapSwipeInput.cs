using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

// Week 2 Lab A, Part D. Recogniser only: it raises events, RunnerPlayer owns the verb.
// Swipe only: Pixel Sprint has no tap action, so the lab's tap branch was removed.
// Change from the lab sheet: a swipe fires as soon as the finger passes swipeDp
// (during Moved), not on release. In a runner, waiting for the finger to lift costs
// 100-200 ms of reaction time. A per-touch flag stops the same touch firing twice.
public class TapSwipeInput : MonoBehaviour
{
    public float swipeDp = 40f;     // distance in dp, not pixels (tuned on the S22)

    public static event System.Action<Vector2> Swiped;   // normalised direction

    const int MaxTracked = 10;
    readonly int[] firedIds = new int[MaxTracked];
    int firedCount;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
        TouchSimulation.Enable();   // mouse drags act as touches in the Game view
#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        TouchSimulation.Disable();
#endif
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        if (LifecycleGuard.IsPaused) return;   // timeScale = 0 does not stop Update

        float px = swipeDp * Mathf.Max(Screen.dpi, 160f) / 160f;

        foreach (var t in Touch.activeTouches)
        {
            int id = t.touchId;
            bool fired = HasFired(id);
            Vector2 d = t.screenPosition - t.startScreenPosition;

            if (!fired && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Ended)
                && d.magnitude >= px)
            {
                MarkFired(id);
                Swiped?.Invoke(d.normalized);
                continue;
            }

            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                ClearFired(id);
        }

        // Keyboard fallback for the Editor and for testers with a keyboard.
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) Swiped?.Invoke(Vector2.left);
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) Swiped?.Invoke(Vector2.right);
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) Swiped?.Invoke(Vector2.up);
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) Swiped?.Invoke(Vector2.down);
        }
    }

    bool HasFired(int id)
    {
        for (int i = 0; i < firedCount; i++) if (firedIds[i] == id) return true;
        return false;
    }

    void MarkFired(int id)
    {
        if (firedCount < MaxTracked) firedIds[firedCount++] = id;
    }

    void ClearFired(int id)
    {
        for (int i = 0; i < firedCount; i++)
            if (firedIds[i] == id) { firedIds[i] = firedIds[--firedCount]; return; }
    }
}
