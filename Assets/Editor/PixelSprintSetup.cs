using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Menu: Pixel Sprint > Build Everything
// Builds the Boot / Menu / Game / Result scenes, chunk prefabs, materials, UI,
// three quality levels and the Android player settings the labs ask for.
// Safe to run again: it overwrites the generated scenes and prefabs.
public static class PixelSprintSetup
{
    const string ScenesDir = "Assets/Scenes";
    const string MatDir = "Assets/Art/Materials";
    const string ChunkDir = "Assets/Prefabs/Chunks";
    const string AudioDir = "Assets/Audio";
    const string ModelDir = "Assets/Art/Models";

    // Road layout (metres). Lanes at +-LaneX; the player hitbox stays 0.7 m wide.
    const float LaneX = 1.6f, RoadW = 4.6f, CurbX = 2.45f, LampX = 2.45f;   // lamps stand on the curbs
    const float RobotSize = 1.2f;   // robot height as a fraction of the 0.8 m player box (about 0.96 m)

    static readonly Color Bg = new Color(0.08f, 0.09f, 0.16f);
    static readonly Color Panel = new Color(0.06f, 0.07f, 0.12f, 1f);   // solid: Settings must not show through About
    static readonly Color Dim = new Color(0f, 0f, 0f, 0.7f);
    static readonly Color Accent = new Color(0.0f, 0.78f, 0.68f);
    static readonly Color ButtonCol = new Color(0.2f, 0.24f, 0.36f);
    static readonly Color Gold = new Color(0.95f, 0.75f, 0.2f);

    [MenuItem("Pixel Sprint/Build Everything")]
    public static void BuildEverything()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Folder("Assets/Art"); Folder(MatDir); Folder("Assets/Prefabs"); Folder(ChunkDir); Folder(ScenesDir);

        ConfigureAudio();
        var mats = new Mats();
        var chunks = CreateChunkPrefabs(mats);
        CreateQualityLevels();
        ConfigurePlayer();

        BuildBoot();
        BuildMenu();
        BuildGame(chunks, mats);
        BuildResult();
        SetBuildScenes();

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene($"{ScenesDir}/Boot.unity");
        Debug.Log("[setup] Pixel Sprint built. Open Boot and press Play (or press Play in any scene).");
    }

    // ---------------------------------------------------------------- assets

    static void Folder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
    }

    class Mats
    {
        public Material floor = Mat("Floor", new Color(0.17f, 0.18f, 0.26f));
        public Material stripe = Mat("Stripe", new Color(0.85f, 0.85f, 0.9f));
        public Material curb = Mat("Curb", new Color(0.35f, 0.4f, 0.55f));
        public Material hazard = Mat("Hazard", new Color(0.9f, 0.16f, 0.22f));
        public Material hurdle = Mat("Hurdle", new Color(1f, 0.55f, 0.1f));
        public Material bar = Mat("Bar", new Color(0.6f, 0.35f, 0.95f));
        public Material player = Mat("Player", new Color(0.0f, 0.95f, 0.83f));
        public Material finish = Mat("Finish", new Color(0.98f, 0.82f, 0.2f));
        public Material bulb = UnlitMat("LampBulb", new Color(1f, 0.9f, 0.55f), false);
        public Material pool = UnlitMat("LampPool", new Color(1f, 0.93f, 0.6f, 0.18f), true);
    }

    static Material Mat(string name, Color c)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Lit");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c);
        EditorUtility.SetDirty(m);
        return m;
    }

    // Week 9 Lab A audio budget: short SFX, Decompress On Load, ADPCM, mono, 22050 Hz.
    static void ConfigureAudio()
    {
        foreach (var name in new[] { "lane", "jump", "slide", "coin", "crash", "win" })
        {
            string path = $"{AudioDir}/{name}.wav";
            AssetDatabase.ImportAsset(path);
            if (!(AssetImporter.GetAtPath(path) is AudioImporter imp)) { Debug.LogWarning($"[setup] missing {path}"); continue; }
            imp.forceToMono = true;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.ADPCM;
            s.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
            s.sampleRateOverride = 22050;
            imp.defaultSampleSettings = s;
            imp.SaveAndReimport();
        }
    }

    static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/{name}.wav");

    static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material m, bool shadows)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());   // hit tests are done in code, no physics
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
        return go;
    }

    // Six road pieces. Obstacles: (kind, lane sign, centre z, depth).
    // block  = tall red block in one lane (switch lanes)
    // hurdle = low orange barrier across both lanes (jump)
    // bar    = purple overhead bar across both lanes (slide)
    const int Block = 0, Hurdle = 1, Bar = 2;

    static Chunk[] CreateChunkPrefabs(Mats mats)
    {
        // Remove old pieces so the pool only picks up the current set.
        foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { ChunkDir }))
            AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(g));

        var patterns = new (string name, (int kind, float lane, float z, float depth)[] obs)[]
        {
            ("Chunk_0_Empty",  new (int, float, float, float)[0]),
            ("Chunk_1_Block",  new[] { (Block, -1f, 10f, 1.2f) }),
            ("Chunk_2_Hurdle", new[] { (Hurdle, 0f, 10f, 0.4f) }),
            ("Chunk_3_Bar",    new[] { (Bar, 0f, 10f, 0.6f) }),
            ("Chunk_4_Zigzag", new[] { (Block, -1f, 4f, 1.2f), (Block, 1f, 14f, 1.2f) }),
            ("Chunk_5_Combo",  new[] { (Block, -1f, 2f, 1.2f), (Hurdle, 0f, 9f, 0.4f), (Bar, 0f, 18f, 0.6f) }),
        };

        var result = new Chunk[patterns.Length];
        for (int i = 0; i < patterns.Length; i++)
        {
            var root = new GameObject(patterns[i].name);
            var chunk = root.AddComponent<Chunk>();
            chunk.length = 20f;
            Cube("Floor", root.transform, new Vector3(0f, -0.1f, 10f), new Vector3(RoadW, 0.2f, 20f), mats.floor, false);
            Cube("Stripe", root.transform, new Vector3(0f, 0.005f, 10f), new Vector3(0.08f, 0.01f, 20f), mats.stripe, false);
            Cube("CurbL", root.transform, new Vector3(-CurbX, 0.15f, 10f), new Vector3(0.3f, 0.3f, 20f), mats.curb, false);
            Cube("CurbR", root.transform, new Vector3(CurbX, 0.15f, 10f), new Vector3(0.3f, 0.3f, 20f), mats.curb, false);

            var obs = patterns[i].obs;
            chunk.obstacles = new Transform[obs.Length];
            for (int k = 0; k < obs.Length; k++)
            {
                var (kind, lane, z, depth) = obs[k];
                GameObject o;
                if (kind == Block)
                    o = Cube("block", root.transform, new Vector3(lane * LaneX, 0.8f, z), new Vector3(1.8f, 1.6f, depth), mats.hazard, true);
                else if (kind == Hurdle)
                    o = Cube("hurdle", root.transform, new Vector3(0f, 0.25f, z), new Vector3(RoadW, 0.5f, depth), mats.hurdle, true);
                else
                    o = Cube("bar", root.transform, new Vector3(0f, 1.275f, z), new Vector3(RoadW, 1.45f, depth), mats.bar, true);

                // The cube is the hitbox. If the model exists, hide the cube and stretch the
                // model to exactly the hitbox size, so what you see is what you can hit.
                var model = Model(kind == Block ? "Kenney/dumpster.fbx"
                                : kind == Hurdle ? "Kenney/construction-barrier.fbx"
                                : "Kenney/construction-barrier.fbx");
                if (model != null)
                {
                    o.GetComponent<MeshRenderer>().enabled = false;
                    // Fit in chunk space, then parent to the hitbox keeping its world size, so the
                    // model moves with the hitbox when Chunk.Activate mirrors it to the other lane.
                    var vis = Fit(model, root.transform, "Model", o.transform.localPosition, o.transform.localScale, false);
                    vis.transform.SetParent(o.transform, true);
                }

                if (kind == Bar)
                {
                    // Posts are decoration only (outside the lanes, not in the hit test).
                    Cube("PostL", root.transform, new Vector3(-CurbX, 0.3f, z), new Vector3(0.2f, 0.6f, 0.2f), mats.curb, true);
                    Cube("PostR", root.transform, new Vector3(CurbX, 0.3f, z), new Vector3(0.2f, 0.6f, 0.2f), mats.curb, true);
                }
                chunk.obstacles[k] = o.transform;
            }

            // Street lamps for decoration, outside the lanes (not in the hit test).
            // One lamp per road piece, left on even pieces and right on odd ones, so they are
            // spread out instead of standing in pairs. The glow is fake (unlit materials, no Light).
            var lamp = Model("Kenney/light-square.fbx");
            if (lamp != null) StreetLamp(lamp, root.transform, i % 2 == 0, mats);

            string path = $"{ChunkDir}/{patterns[i].name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            result[i] = prefab.GetComponent<Chunk>();
        }
        return result;
    }

    // ---------------------------------------------------------------- settings

    // Week 9 Lab A: Low / Mid / High, one URP asset each, Mid is the Android default.
    static void CreateQualityLevels()
    {
        var low = UrpCopy("URP-Low", 0.75f, 1, false, 1024, 20f, false);
        var mid = UrpCopy("URP-Mid", 0.9f, 2, true, 1024, 20f, true);
        var high = UrpCopy("URP-High", 1f, 4, true, 2048, 40f, true);
        if (low == null || mid == null || high == null) return;

        var qsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0];
        var so = new SerializedObject(qsAsset);
        var arr = so.FindProperty("m_QualitySettings");

        if (arr.arraySize == 0 || arr.GetArrayElementAtIndex(0).FindPropertyRelative("name").stringValue != "Low")
        {
            int mobile = 0;
            for (int i = 0; i < arr.arraySize; i++)
                if (arr.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == "Mobile") mobile = i;
            arr.InsertArrayElementAtIndex(mobile);
            arr.InsertArrayElementAtIndex(mobile);
            for (int k = 0; k < 3; k++) arr.MoveArrayElement(mobile + k, k);
        }

        ConfigureLevel(arr.GetArrayElementAtIndex(0), "Low", low, 1, 0);
        ConfigureLevel(arr.GetArrayElementAtIndex(1), "Mid", mid, 0, 1);
        ConfigureLevel(arr.GetArrayElementAtIndex(2), "High", high, 0, 2);

        var map = so.FindProperty("m_PerPlatformDefaultQuality");
        if (map != null)
            for (int i = 0; i < map.arraySize; i++)
            {
                var e = map.GetArrayElementAtIndex(i);
                var first = e.FindPropertyRelative("first");
                var second = e.FindPropertyRelative("second");
                if (first == null || second == null) continue;
                if (first.stringValue == "Android") second.intValue = 1;
                if (first.stringValue == "Standalone") second.intValue = arr.arraySize - 1;
            }
        var current = so.FindProperty("m_CurrentQuality");
        if (current != null) current.intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    static void ConfigureLevel(SerializedProperty level, string name, RenderPipelineAsset rp, int mipLimit, int aniso)
    {
        level.FindPropertyRelative("name").stringValue = name;
        Prop(level, "customRenderPipeline", p => p.objectReferenceValue = rp);
        Prop(level, "globalTextureMipmapLimit", p => p.intValue = mipLimit);
        Prop(level, "anisotropicTextures", p => p.intValue = aniso);
        Prop(level, "streamingMipmapsActive", p => p.boolValue = true);
        Prop(level, "vSyncCount", p => p.intValue = 0);
    }

    static void Prop(SerializedProperty parent, string name, System.Action<SerializedProperty> set)
    {
        var p = parent.FindPropertyRelative(name);
        if (p != null) set(p); else Debug.LogWarning($"[setup] quality field {name} not found");
    }

    static UniversalRenderPipelineAsset UrpCopy(string name, float scale, int msaa, bool shadows, int shadowRes, float shadowDist, bool hdr)
    {
        const string src = "Assets/Settings/Mobile_RPAsset.asset";
        string dst = $"Assets/Settings/{name}.asset";
        if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(dst) == null && !AssetDatabase.CopyAsset(src, dst))
        {
            Debug.LogError($"[setup] could not copy {src} to {dst}");
            return null;
        }
        var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(dst);
        var so = new SerializedObject(a);
        void F(string f, float v) { var p = so.FindProperty(f); if (p != null) p.floatValue = v; }
        void I(string f, int v) { var p = so.FindProperty(f); if (p != null) p.intValue = v; }
        void B(string f, bool v) { var p = so.FindProperty(f); if (p != null) p.boolValue = v; }
        F("m_RenderScale", scale);
        I("m_MSAA", msaa);
        B("m_MainLightShadowsSupported", shadows);
        I("m_MainLightShadowmapResolution", shadowRes);
        F("m_ShadowDistance", shadowDist);
        B("m_SupportsHDR", hdr);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(a);
        return a;
    }

    static void ConfigurePlayer()
    {
        PlayerSettings.productName = "Pixel Sprint";
        if (PlayerSettings.bundleVersion != "1.0.0")     // CA3 final build
        {
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = Mathf.Max(PlayerSettings.Android.bundleVersionCode + 1, 4);
        }
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;   // MDA: portrait, one thumb
        PlayerSettings.Android.optimizedFramePacing = true;
        PlayerSettings.Android.renderOutsideSafeArea = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.forceInternetPermission = false;   // the game makes no network calls
        Debug.Log($"[setup] Player: {PlayerSettings.productName} v{PlayerSettings.bundleVersion} " +
                  $"code {PlayerSettings.Android.bundleVersionCode}, Portrait, IL2CPP, ARM64. " +
                  "If your Android Build Profile overrides Player Settings, set the same values there.");
    }

    static void SetBuildScenes()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{ScenesDir}/Boot.unity", true),
            new EditorBuildSettingsScene($"{ScenesDir}/Menu.unity", true),
            new EditorBuildSettingsScene($"{ScenesDir}/Game.unity", true),
            new EditorBuildSettingsScene($"{ScenesDir}/Result.unity", true),
        };
    }

    // ---------------------------------------------------------------- scenes

    static UnityEngine.SceneManagement.Scene NewScene() =>
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

    static void Save(UnityEngine.SceneManagement.Scene s, string name) =>
        EditorSceneManager.SaveScene(s, $"{ScenesDir}/{name}.unity");

    static Camera MakeCamera(bool tagMain)
    {
        var go = new GameObject("Main Camera");
        if (tagMain) go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Bg;
        go.AddComponent<UniversalAdditionalCameraData>();
        return cam;
    }

    static void BuildBoot()
    {
        var scene = NewScene();
        var cam = MakeCamera(true);
        cam.cullingMask = 0;

        var app = new GameObject("App");
        app.AddComponent<MobileBootstrap>();
        app.AddComponent<AudioListener>();   // one persistent listener for every scene
        app.AddComponent<DeviceTier>();
        app.AddComponent<Bootstrap>();
        var loader = app.AddComponent<SceneLoader>();
        app.AddComponent<LifecycleGuard>();
        app.AddComponent<BackRouter>();
        app.AddComponent<TapSwipeInput>();
        app.AddComponent<Wallet>();
        app.AddComponent<WalletPersistence>();
        app.AddComponent<FrameTimeSampler>();
        app.AddComponent<AdaptiveBootstrap>();
        var probe = app.AddComponent<RenderScaleProbe>();
        var appUi = app.AddComponent<AppUI>();

        var es = new GameObject("EventSystem");
        es.transform.SetParent(app.transform, false);
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        var canvas = MakeCanvas("AppCanvas", app.transform, 100, out var safe);

        // Performance overlay (Week 7 Lab B), top-left inside the safe area.
        var overlay = canvas.gameObject.AddComponent<ThermalOverlay>();
        var numbers = Text("ThermalLabel", safe, "-- ms", 30, TextAlignmentOptions.TopLeft, false);
        Place(numbers.rectTransform, new Vector2(0, 1), new Vector2(20, -200), new Vector2(560, 90));
        var status = Text("ThermalStatus", safe, "", 26, TextAlignmentOptions.TopLeft, false);
        Place(status.rectTransform, new Vector2(0, 1), new Vector2(20, -290), new Vector2(700, 50));
        SetRef(overlay, "label", numbers);
        SetRef(overlay, "status", status);

        // Render-scale probe button (Week 3 Lab A), Development Builds only.
        var probeBtn = Button("ProbeButton", safe, "Probe", ButtonCol, 30);
        Place((RectTransform)probeBtn.transform, new Vector2(0, 0), new Vector2(20, 20), new Vector2(170, 90));
        On(probeBtn, probe.Toggle);
        SetRef(probe, "probeButton", probeBtn.gameObject);

        // Pause panel (Week 2 Lab B).
        var pauseMenu = canvas.gameObject.AddComponent<PauseMenu>();
        var pausePanel = FullPanel("PausePanel", canvas, Dim, out var pauseCol);
        Title(pauseCol, "Paused");
        On(MenuButton(pauseCol, "Resume", Accent), pauseMenu.OnResumePressed);
        On(MenuButton(pauseCol, "Settings", ButtonCol), pauseMenu.OnSettingsPressed);
        On(MenuButton(pauseCol, "Main menu", ButtonCol), pauseMenu.OnMenuPressed);
        SetRef(pauseMenu, "panel", pausePanel);

        // Settings panel.
        var settingsGo = FullPanel("SettingsPanel", canvas, Panel, out var setCol);
        var settings = settingsGo.AddComponent<SettingsPanel>();
        Title(setCol, "Settings");
        var hap = ToggleRow(setCol, "Vibration on crash");
        var motion = ToggleRow(setCol, "Reduce motion (no screen shake)");
        var ov = ToggleRow(setCol, "Performance overlay");
        UnityEventTools.AddPersistentListener(hap.onValueChanged, new UnityAction<bool>(settings.SetHaptics));
        UnityEventTools.AddPersistentListener(motion.onValueChanged, new UnityAction<bool>(settings.SetReduceMotion));
        UnityEventTools.AddPersistentListener(ov.onValueChanged, new UnityAction<bool>(settings.SetOverlay));
        var sizeLabel = Text("TextSizeLabel", setCol, "Text size: Normal", 44, TextAlignmentOptions.Left);
        Layout(sizeLabel.gameObject, 80);
        var sizeRow = Rect("TextSizeRow", setCol);
        Layout(sizeRow.gameObject, 130);
        var h = sizeRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 20; h.childControlWidth = h.childControlHeight = true; h.childForceExpandWidth = h.childForceExpandHeight = true;
        On(Button("Small", sizeRow, "Small", ButtonCol, 40), settings.SetTextSmall);
        On(Button("Normal", sizeRow, "Normal", ButtonCol, 44), settings.SetTextNormal);
        On(Button("Large", sizeRow, "Large", ButtonCol, 52), settings.SetTextLarge);
        On(MenuButton(setCol, "About", ButtonCol), settings.OpenAbout);
        On(MenuButton(setCol, "Close", Accent), settings.Close);
        SetRef(settings, "hapticsToggle", hap);
        SetRef(settings, "reduceMotionToggle", motion);
        SetRef(settings, "overlayToggle", ov);
        SetRef(settings, "textSizeLabel", sizeLabel);

        // About panel with the build stamp (Week 8 Lab A).
        var aboutGo = FullPanel("AboutPanel", canvas, Panel, out var aboutCol);
        Title(aboutCol, "About");
        var stamp = Text("BuildLabel", aboutCol, "build stamp", 36, TextAlignmentOptions.TopLeft);
        Layout(stamp.gameObject, 560);
        var bs = aboutGo.AddComponent<BuildStamp>();
        SetRef(bs, "label", stamp);
        On(MenuButton(aboutCol, "Close", Accent), appUi.CloseTop);

        appUi.pausePanel = pausePanel;
        appUi.settingsPanel = settingsGo;
        appUi.aboutPanel = aboutGo;

        // Loading screen (Week 5 Lab B): last child so it draws on top.
        var loading = Rect("LoadingScreen", canvas);
        Stretch(loading);
        loading.gameObject.AddComponent<Image>().color = Color.black;
        var lt = Text("LoadingText", loading, "Loading", 56, TextAlignmentOptions.Center);
        Place(lt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(800, 100));
        var bar = MakeSlider(loading);
        SetRef(loader, "bar", bar);
        SetRef(loader, "loadingScreen", loading.gameObject);

        // Panels start hidden; AppUI / PauseMenu / SceneLoader show them when needed.
        pausePanel.SetActive(false);
        settingsGo.SetActive(false);
        aboutGo.SetActive(false);
        loading.gameObject.SetActive(false);

        Save(scene, "Boot");
    }

    static void BuildMenu()
    {
        var scene = NewScene();
        MakeCamera(true);
        var canvas = MakeCanvas("Canvas", null, 0, out var safe);
        var col = Column(safe, 0.5f);

        // Logo-style title: fixed size (not scaled by Text size) so it always fits the width.
        var title = Text("Title", col, "PIXEL SPRINT", 110, TextAlignmentOptions.Center, false);
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.color = Accent; title.fontStyle = FontStyles.Bold;
        Layout(title.gameObject, 200);
        var best = Text("Best", col, "Best 0 m", 50, TextAlignmentOptions.Center);
        Layout(best.gameObject, 90);
        var how = Text("HowTo", col, "Swipe left/right to dodge, up to jump, down to slide", 40, TextAlignmentOptions.Center);
        how.color = new Color(1, 1, 1, 0.75f);
        Layout(how.gameObject, 120);

        var menu = canvas.gameObject.AddComponent<MenuScreen>();
        var play = MenuButton(col, "PLAY", Accent, 72, 220);
        On(play, menu.OnPlay);

        var coins = Text("Coins", col, "Coins 0", 48, TextAlignmentOptions.Center);
        coins.color = Gold;
        Layout(coins.gameObject, 90);
        var upgrade = MenuButton(col, "Upgrade", ButtonCol, 40);
        var hud = canvas.gameObject.AddComponent<WalletHud>();
        On(upgrade, hud.OnUpgradePressed);
        SetRef(hud, "coinsLabel", coins);
        SetRef(hud, "upgradeLabel", upgrade.GetComponentInChildren<TextMeshProUGUI>());
        SetRef(hud, "upgradeButton", upgrade);

        On(MenuButton(col, "Settings", ButtonCol), menu.OnSettings);

        SetRef(menu, "bestLabel", best);
        canvas.gameObject.AddComponent<MenuReady>();
        Save(scene, "Menu");
    }

    static void BuildResult()
    {
        var scene = NewScene();
        MakeCamera(true);
        var canvas = MakeCanvas("Canvas", null, 0, out var safe);
        var col = Column(safe, 0.5f);
        var result = canvas.gameObject.AddComponent<ResultScreen>();

        var title = Text("Title", col, "Crashed!", 96, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        Layout(title.gameObject, 170);
        var score = Text("Score", col, "0 m", 80, TextAlignmentOptions.Center);
        score.color = Accent;
        Layout(score.gameObject, 130);
        var best = Text("Best", col, "Best 0 m", 46, TextAlignmentOptions.Center);
        Layout(best.gameObject, 80);
        var earned = Text("Earned", col, "+0 coins", 46, TextAlignmentOptions.Center);
        earned.color = Gold;
        Layout(earned.gameObject, 80);

        On(MenuButton(col, "PLAY AGAIN", Accent, 64, 220), result.OnRetry);

        var coins = Text("Coins", col, "Coins 0", 44, TextAlignmentOptions.Center);
        coins.color = Gold;
        Layout(coins.gameObject, 80);
        var upgrade = MenuButton(col, "Upgrade", ButtonCol, 40);
        var hud = canvas.gameObject.AddComponent<WalletHud>();
        On(upgrade, hud.OnUpgradePressed);
        SetRef(hud, "coinsLabel", coins);
        SetRef(hud, "upgradeLabel", upgrade.GetComponentInChildren<TextMeshProUGUI>());
        SetRef(hud, "upgradeButton", upgrade);

        On(MenuButton(col, "Main menu", ButtonCol), result.OnMenu);

        SetRef(result, "titleLabel", title);
        SetRef(result, "scoreLabel", score);
        SetRef(result, "bestLabel", best);
        SetRef(result, "coinsLabel", earned);
        Save(scene, "Result");
    }

    static void BuildGame(Chunk[] chunks, Mats mats)
    {
        var scene = NewScene();

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Bg;
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 120f;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.55f);

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.shadows = LightShadows.Hard;
        light.intensity = 1.1f;
        lightGo.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

        var cam = MakeCamera(true);
        cam.farClipPlane = 130f;
        var follow = cam.gameObject.AddComponent<CameraFollow>();

        var playerGo = new GameObject("Player");
        var player = playerGo.AddComponent<RunnerPlayer>();
        var visual = Cube("Visual", playerGo.transform, new Vector3(0, 0.45f, 0), new Vector3(0.8f, 0.8f, 0.8f), mats.player, true);
        player.visual = visual.transform;
        var robot = Model("Quaternius/Robot.fbx");
        if (robot != null)
        {
            visual.GetComponent<MeshRenderer>().enabled = false;
            // Set up the animation first: it re-imports the FBX, which would reset a fitted instance.
            var ctrl = RobotController($"{ModelDir}/Quaternius/Robot.fbx");
            robot = Model("Quaternius/Robot.fbx");
            // Fit into the unit cube of Visual; RunnerPlayer scales Visual for standing and sliding.
            // Sized by height: the model is measured in T-pose, so its width (arms out) is misleading.
            var r = Fit(robot, visual.transform, "Robot", Vector3.zero, new Vector3(100f, RobotSize, 100f), true, 0f);
            if (ctrl != null)
            {
                if (!r.TryGetComponent(out Animator anim)) anim = r.AddComponent<Animator>();
                anim.runtimeAnimatorController = ctrl;
                anim.applyRootMotion = false;
                player.anim = anim;
            }
        }
        follow.target = playerGo.transform;
        follow.offset = new Vector3(0f, 7f, -8.5f);   // higher and further back for the wider road
        follow.pitch = 32f;
        follow.horizontalFov = 52f;
        player.laneX = LaneX;

        var poolGo = new GameObject("ChunkPool");
        var pool = poolGo.AddComponent<ChunkPool>();
        // Reload from disk: references kept in memory across NewScene calls can go stale.
        var loaded = new Chunk[chunks.Length];
        var guids = AssetDatabase.FindAssets("t:Prefab", new[] { ChunkDir });
        var paths = new System.Collections.Generic.List<string>();
        foreach (var g in guids) paths.Add(AssetDatabase.GUIDToAssetPath(g));
        paths.Sort(System.StringComparer.Ordinal);
        loaded = new Chunk[paths.Count];
        for (int i = 0; i < paths.Count; i++)
            loaded[i] = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]).GetComponent<Chunk>();
        SetArray(pool, "prefabs", loaded);
        Debug.Log($"[setup] chunk pool has {loaded.Length} road pieces");
        var spawner = new GameObject("ChunkSpawner").AddComponent<ChunkSpawner>();
        SetRef(spawner, "pool", pool);

        var gate = new GameObject("FinishGate");
        Cube("PostL", gate.transform, new Vector3(-2f, 1.5f, 0f), new Vector3(0.3f, 3f, 0.3f), mats.finish, true);
        Cube("PostR", gate.transform, new Vector3(2f, 1.5f, 0f), new Vector3(0.3f, 3f, 0.3f), mats.finish, true);
        Cube("Banner", gate.transform, new Vector3(0f, 3f, 0f), new Vector3(4.3f, 0.5f, 0.2f), mats.finish, true);

        // HUD (safe area) + full-screen flash outside it.
        var canvas = MakeCanvas("HUD", null, 0, out var safe);
        var flashRt = Rect("Flash", canvas);
        Stretch(flashRt);
        flashRt.SetAsFirstSibling();
        var flash = flashRt.gameObject.AddComponent<Image>();
        flash.raycastTarget = false; flash.enabled = false;

        var hud = canvas.gameObject.AddComponent<GameHud>();
        var dist = Text("Distance", safe, "0 / 600 m", 52, TextAlignmentOptions.TopLeft);
        Place(dist.rectTransform, new Vector2(0, 1), new Vector2(30, -30), new Vector2(600, 80));
        var coins = Text("Coins", safe, "0", 52, TextAlignmentOptions.TopLeft);
        coins.color = Gold;
        Place(coins.rectTransform, new Vector2(0, 1), new Vector2(30, -115), new Vector2(300, 90));
        var popup = Text("CoinPopup", safe, "+3", 52, TextAlignmentOptions.TopLeft);
        popup.color = Gold; popup.enabled = false;
        Place(popup.rectTransform, new Vector2(0, 1), new Vector2(220, -115), new Vector2(200, 90));
        var pause = Button("PauseButton", safe, "II", ButtonCol, 60);
        Place((RectTransform)pause.transform, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(150, 150));
        On(pause, hud.OnPausePressed);
        var countdown = Text("Countdown", safe, "3", 220, TextAlignmentOptions.Center);
        countdown.fontStyle = FontStyles.Bold;
        Place(countdown.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 200), new Vector2(500, 300));
        var hint = Text("Hint", safe, "Swipe left/right: dodge the bins\nUp: jump the low railing\nDown: slide under the beam", 46, TextAlignmentOptions.Center);
        Place(hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -500), new Vector2(980, 260));

        SetRef(hud, "distanceLabel", dist);
        SetRef(hud, "coinsLabel", coins);
        SetRef(hud, "countdownLabel", countdown);
        SetRef(hud, "hint", hint.gameObject);

        var fxGo = new GameObject("FeedbackFx");
        var source = fxGo.AddComponent<AudioSource>();
        source.playOnAwake = false;
        var fx = fxGo.AddComponent<FeedbackFx>();
        SetRef(fx, "source", source);
        SetRef(fx, "laneClip", Clip("lane"));
        SetRef(fx, "jumpClip", Clip("jump"));
        SetRef(fx, "slideClip", Clip("slide"));
        SetRef(fx, "coinClip", Clip("coin"));
        SetRef(fx, "crashClip", Clip("crash"));
        SetRef(fx, "winClip", Clip("win"));
        SetRef(fx, "flash", flash);
        SetRef(fx, "coinPopup", popup);
        SetRef(fx, "cameraFollow", follow);

        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        SetRef(gm, "player", player);
        SetRef(gm, "spawner", spawner);
        SetRef(gm, "fx", fx);
        SetRef(gm, "hud", hud);
        SetRef(gm, "finishGate", gate.transform);

        Save(scene, "Game");
    }

    // ---------------------------------------------------------------- model helpers

    static GameObject Model(string file) => AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelDir}/{file}");

    // Instantiates a model and scales/positions it so its bounds fill 'size' centred on 'center'
    // (in the parent's local space). uniform keeps proportions (characters, lamps).
    static GameObject Fit(GameObject asset, Transform parent, string name, Vector3 center, Vector3 size, bool uniform, float yaw = 0f)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.name = name;
        go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, yaw, 0f));
        go.transform.localScale = Vector3.one;
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) { Debug.LogWarning($"[setup] {name}: no renderers"); go.transform.SetParent(parent, false); return go; }
        // Measure the meshes themselves: a skinned (animated) renderer's bounds in the
        // Editor can be far off, which made the robot much too big.
        bool any = false;
        var b = new Bounds();
        foreach (var r in rs)
        {
            Mesh mesh = r is SkinnedMeshRenderer smr ? smr.sharedMesh
                      : r.TryGetComponent(out MeshFilter mf) ? mf.sharedMesh : null;
            if (mesh == null) continue;
            var lb = mesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var corner = lb.center + Vector3.Scale(lb.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var w = r.transform.TransformPoint(corner);
                if (!any) { b = new Bounds(w, Vector3.zero); any = true; } else b.Encapsulate(w);
            }
        }
        if (!any) { Debug.LogWarning($"[setup] {name}: no mesh found to size"); go.transform.SetParent(parent, false); return go; }
        var sc = new Vector3(size.x / Mathf.Max(b.size.x, 1e-4f), size.y / Mathf.Max(b.size.y, 1e-4f), size.z / Mathf.Max(b.size.z, 1e-4f));
        if (uniform) { float m = Mathf.Min(sc.x, Mathf.Min(sc.y, sc.z)); sc = new Vector3(m, m, m); }
        go.transform.SetParent(parent, false);
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        go.transform.localScale = sc;
        go.transform.localPosition = center - Vector3.Scale(sc, b.center);
        foreach (var r in rs) r.shadowCastingMode = ShadowCastingMode.On;
        if (name == "Robot") Debug.Log($"[setup] robot measured {b.size}, scaled by {sc.x:F3}");
        return go;
    }

    // light-square.fbx: pole base at the model origin, arm along -Z once imported.
    // Scaled by height (3 m), stood on the 0.3 m curb, arm turned in over the road
    // (checked in Play mode: yaw -90 turns the arm to +X for the left lamp, +90 to -X for the right).
    static void StreetLamp(GameObject asset, Transform parent, bool left, Mats mats)
    {
        const float z = 10f;
        float x = left ? -LampX : LampX;
        var go = Fit(asset, parent, left ? "LampL" : "LampR", new Vector3(x, 1.5f, z), new Vector3(100f, 3f, 100f), true, left ? -90f : 90f);
        go.transform.localPosition = new Vector3(x, 0.3f, z);

        // Where the lamp head is: the end of the arm, at the top.
        var b = new Bounds(go.transform.position, Vector3.zero);
        foreach (var r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
        float headX = left ? b.max.x - 0.2f : b.min.x + 0.2f;
        float headY = b.max.y - 0.1f;

        // Bright bulb under the head and a soft pool of light on the road below it.
        Glow("Bulb", parent, PrimitiveType.Cube, new Vector3(headX, headY - 0.05f, z), new Vector3(0.3f, 0.06f, 0.3f), mats.bulb);
        Glow("LightPool", parent, PrimitiveType.Cylinder, new Vector3(headX, 0.012f, z), new Vector3(2.4f, 0.001f, 2.4f), mats.pool);
    }

    static void Glow(string name, Transform parent, PrimitiveType shape, Vector3 pos, Vector3 scale, Material m)
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    // Unlit material: always full brightness, so it reads as a lit bulb without a real Light.
    static Material UnlitMat(string name, Color c, bool transparent)
    {
        string path = $"{MatDir}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c);
        if (transparent)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    // Animator controller with Idle, Run, Jump, Death and Dance states from the robot's clips.
    // Idle and Run loop; Jump, Death and Dance play once. GameManager / RunnerPlayer switch states.
    static RuntimeAnimatorController RobotController(string fbxPath)
    {
        if (!(AssetImporter.GetAtPath(fbxPath) is ModelImporter imp)) return null;
        var clips = imp.defaultClipAnimations;
        if (clips == null || clips.Length == 0) return null;
        foreach (var c in clips)
        {
            string n = c.name.ToLowerInvariant();
            c.loopTime = n.Contains("idle") || n.Contains("run");
        }
        imp.clipAnimations = clips;
        imp.SaveAndReimport();

        var found = new System.Collections.Generic.Dictionary<string, AnimationClip>();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
        {
            if (!(o is AnimationClip ac) || ac.name.StartsWith("__preview__")) continue;
            string n = ac.name.ToLowerInvariant();
            if (n.Contains("idle") && !found.ContainsKey("Idle")) found["Idle"] = ac;
            else if (n.Contains("run") && !found.ContainsKey("Run")) found["Run"] = ac;
            else if (n.Contains("jump") && !found.ContainsKey("Jump")) found["Jump"] = ac;
            else if (n.Contains("death") && !found.ContainsKey("Death")) found["Death"] = ac;
            else if (n.Contains("dance") && !found.ContainsKey("Dance")) found["Dance"] = ac;
        }
        if (!found.ContainsKey("Run")) { Debug.LogWarning("[setup] no run clip found in Robot.fbx"); return null; }

        string path = $"{ModelDir}/Quaternius/Robot.controller";
        AssetDatabase.DeleteAsset(path);
        var ctrl = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        UnityEditor.Animations.AnimatorState first = null;
        foreach (var name in new[] { "Idle", "Run", "Jump", "Death", "Dance" })
        {
            if (!found.TryGetValue(name, out var clip)) continue;
            var st = sm.AddState(name);
            st.motion = clip;
            if (name == "Idle" || first == null) first = st;
        }
        sm.defaultState = first;
        Debug.Log($"[setup] robot animations: {string.Join(", ", found.Keys)}");
        return ctrl;
    }

    // ---------------------------------------------------------------- UI helpers

    static RectTransform MakeCanvas(string name, Transform parent, int order, out RectTransform safe)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = 5;
        if (parent) go.transform.SetParent(parent, false);
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = order;
        var s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1080, 1920);
        s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        s.matchWidthOrHeight = 0f;
        safe = Rect("SafeArea", go.transform);
        Stretch(safe);
        safe.gameObject.AddComponent<SafeArea>();
        return (RectTransform)go.transform;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Layout(GameObject go, float height)
    {
        if (!go.TryGetComponent(out LayoutElement le)) le = go.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight = height;
    }

    static TextMeshProUGUI Text(string name, Transform parent, string text, float size, TextAlignmentOptions align, bool scalable = true)
    {
        var rt = Rect(name, parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset) t.font = TMP_Settings.defaultFontAsset;
        t.text = text;
        t.fontSize = size;
        t.enableAutoSizing = false;            // TextScale needs Auto Size off
        t.alignment = align;
        t.color = Color.white;
        t.textWrappingMode = TextWrappingModes.Normal;
        // Overflow, not Truncate: Truncate hides a whole line that does not fit, so at Large text
        // size the HUD coin count vanished. Overflow needs no ellipsis glyph either.
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        if (scalable) rt.gameObject.AddComponent<TextScale>();
        return t;
    }

    static Sprite Builtin(string n) => AssetDatabase.GetBuiltinExtraResource<Sprite>($"UI/Skin/{n}.psd");

    static Button Button(string name, Transform parent, string label, Color color, float fontSize)
    {
        var rt = Rect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Builtin("UISprite");
        img.type = Image.Type.Sliced;
        img.color = color;
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        var t = Text("Label", rt, label, fontSize, TextAlignmentOptions.Center);
        Stretch(t.rectTransform);
        t.margin = new Vector4(16, 0, 16, 0);
        return b;
    }

    // Full-width button in a column; 150 px at 1080 reference is well above 48 dp.
    static Button MenuButton(Transform col, string label, Color color, float fontSize = 52, float height = 150)
    {
        var b = Button(label.Replace(" ", ""), col, label, color, fontSize);
        Layout(b.gameObject, height);
        return b;
    }

    static void Title(Transform col, string text)
    {
        var t = Text("Title", col, text, 84, TextAlignmentOptions.Center);
        t.fontStyle = FontStyles.Bold;
        Layout(t.gameObject, 150);
    }

    static RectTransform Column(Transform parent, float anchorY)
    {
        var rt = Rect("Column", parent);
        rt.anchorMin = new Vector2(0.5f, anchorY); rt.anchorMax = new Vector2(0.5f, anchorY);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(920, 0);
        var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        v.spacing = 26;
        v.childAlignment = TextAnchor.MiddleCenter;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = true; v.childForceExpandHeight = false;
        var fit = rt.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return rt;
    }

    static GameObject FullPanel(string name, Transform canvas, Color color, out RectTransform column)
    {
        var rt = Rect(name, canvas);
        Stretch(rt);
        rt.gameObject.AddComponent<Image>().color = color;   // also blocks taps to the game behind
        var safe = Rect("SafeArea", rt);
        Stretch(safe);
        safe.gameObject.AddComponent<SafeArea>();
        column = Column(safe, 0.5f);
        return rt.gameObject;
    }

    static Toggle ToggleRow(Transform col, string label)
    {
        var rt = Rect(label.Split(' ')[0] + "Toggle", col);
        Layout(rt.gameObject, 120);
        var hit = rt.gameObject.AddComponent<Image>();
        hit.color = new Color(1, 1, 1, 0.04f);
        var box = Rect("Box", rt);
        Place(box, new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(100, 100));
        var boxImg = box.gameObject.AddComponent<Image>();
        // Light box with a dark tick: the old dark-blue box with a teal tick was hard to see on the phone.
        boxImg.sprite = Builtin("UISprite"); boxImg.type = Image.Type.Sliced; boxImg.color = new Color(0.93f, 0.94f, 0.96f);
        var check = Rect("Check", box);
        Stretch(check);
        check.offsetMin = new Vector2(12, 12); check.offsetMax = new Vector2(-12, -12);
        var checkImg = check.gameObject.AddComponent<Image>();
        checkImg.sprite = Builtin("Checkmark"); checkImg.color = new Color(0.0f, 0.45f, 0.38f);
        var t = Text("Label", rt, label, 42, TextAlignmentOptions.MidlineLeft);
        Stretch(t.rectTransform);
        t.rectTransform.offsetMin = new Vector2(20, 0);
        t.rectTransform.offsetMax = new Vector2(-130, 0);
        var toggle = rt.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = boxImg;
        toggle.graphic = checkImg;
        toggle.isOn = false;
        return toggle;
    }

    static Slider MakeSlider(Transform parent)
    {
        var rt = Rect("Bar", parent);
        Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(800, 40));
        rt.pivot = new Vector2(0.5f, 0.5f);
        var bg = Rect("Background", rt);
        Stretch(bg);
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.sprite = Builtin("Background"); bgImg.type = Image.Type.Sliced; bgImg.color = ButtonCol;
        var area = Rect("Fill Area", rt);
        Stretch(area);
        var fill = Rect("Fill", area);
        Stretch(fill);
        var fillImg = fill.gameObject.AddComponent<Image>();
        fillImg.sprite = Builtin("UISprite"); fillImg.type = Image.Type.Sliced; fillImg.color = Accent;
        var s = rt.gameObject.AddComponent<Slider>();
        s.fillRect = fill;
        s.handleRect = null;
        s.interactable = false;
        s.transition = Selectable.Transition.None;
        s.minValue = 0; s.maxValue = 1; s.value = 0;
        return s;
    }

    static void On(Button b, UnityAction call) => UnityEventTools.AddPersistentListener(b.onClick, call);

    static void SetRef(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) { Debug.LogError($"[setup] {target.GetType().Name}.{field} not found"); return; }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetArray(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field);
        if (p == null) { Debug.LogError($"[setup] {target.GetType().Name}.{field} not found"); return; }
        p.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
