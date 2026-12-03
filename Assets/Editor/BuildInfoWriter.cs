using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

// Writes the build date into Assets/Resources/BuildInfo.txt just before every player build,
// so the About screen can show when the APK was built.
public class BuildInfoWriter : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        const string path = "Assets/Resources/BuildInfo.txt";
        Directory.CreateDirectory("Assets/Resources");
        File.WriteAllText(path, DateTime.Now.ToString("d MMM yyyy, HH:mm"));
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
    }
}
