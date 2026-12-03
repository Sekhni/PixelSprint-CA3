using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Editor only. When the project opens on an empty "Untitled" scene, open Boot instead,
// and make the Play button always start from Boot (the game's first scene).
[InitializeOnLoad]
public static class OpenBootScene
{
    const string BootPath = "Assets/Scenes/Boot.unity";

    static OpenBootScene()
    {
        EditorApplication.delayCall += Apply;
    }

    static void Apply()
    {
        var boot = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootPath);
        if (boot == null) return;                       // scenes not built yet (run Build Everything)

        EditorSceneManager.playModeStartScene = boot;   // Play always starts in Boot

        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var active = SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(active.path) && !active.isDirty)   // empty Untitled scene only
            EditorSceneManager.OpenScene(BootPath);
    }
}
