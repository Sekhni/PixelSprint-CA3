using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Android back arrives as Escape in the Input System. One router decides what it means:
// 1) ignored while a scene is loading, 2) closes the top menu panel,
// 3) in Game toggles pause, 4) on Result goes back to Menu,
// 5) on the Menu root sends the app to the background (no Quit button on mobile).
public class BackRouter : MonoBehaviour
{
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (SceneLoader.IsLoading) return;
        if (MenuStack.Pop()) return;
        if (GameManager.Instance != null && GameManager.Instance.HandleBack()) return;

        string scene = SceneManager.GetActiveScene().name;
        if (scene == "Result")
        {
            _ = SceneLoader.Instance.Load("Menu", Application.exitCancellationToken);
            return;
        }
        MoveTaskToBack();
    }

    static void MoveTaskToBack()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call<bool>("moveTaskToBack", true);
#else
        Debug.Log("[back] menu root: app would move to background on Android");
#endif
    }
}
