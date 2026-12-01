#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// Tools > Juice > Setup Window
/// Automates the editor work for the Juice Pass. It does NOT create the Shader Graph
/// (build that by hand, see JUICE_GUIDE.md); it creates the material from it once it exists.
public class JuiceEditor : EditorWindow
{
    const string Folder       = "Assets/Juice";
    const string ParticleMat  = Folder + "/FxParticle.mat";
    const string ProfilePath  = Folder + "/JuiceVolumeProfile.asset";
    const string FlashMatPath = Folder + "/SpriteHitFlash.mat";
    const string FlashShader  = "Shader Graphs/SpriteHitFlash";   // name of your Shader Graph asset

    Vector2 scroll;
    string log = "";

    [MenuItem("Tools/Juice/Setup Window")]
    static void Open() => GetWindow<JuiceEditor>("Juice Setup");

    // ------------------------------------------------------------------ UI
    void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Order: 1 > build the Shader Graph by hand (SpriteHitFlash) > 2 > 3 > 4 or 5.\n" +
            "Everything can be undone with Ctrl+Z, but save/commit first.", MessageType.Info);

        EditorGUILayout.LabelField("Status", EditorStyles.boldLabel);
        Status("Particle material", AssetDatabase.LoadAssetAtPath<Material>(ParticleMat) != null);
        Status("Volume profile", AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath) != null);
        Status("Shader Graph 'SpriteHitFlash'", Shader.Find(FlashShader) != null);
        Status("SpriteHitFlash material", AssetDatabase.LoadAssetAtPath<Material>(FlashMatPath) != null);
        EditorGUILayout.Space();

        if (GUILayout.Button("1. Create particle material + Volume profile")) Run(CreateAssets);
        if (GUILayout.Button("2. Create SpriteHitFlash material (needs the Shader Graph)")) Run(CreateFlashMaterial);
        if (GUILayout.Button("3. Setup PREFABS (add HitFlash + flash material)")) Run(SetupPrefabs);
        if (GUILayout.Button("4. Setup OPEN scene")) Run(SetupOpenScene);
        if (GUILayout.Button("5. Setup ALL Level scenes (runs 3 first, saves scenes)")) Run(SetupAllScenes);
        if (GUILayout.Button("Check OPEN scene (read-only report)")) Run(CheckOpenScene);

        EditorGUILayout.Space();
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(true));
        EditorGUILayout.TextArea(log, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
    }

    static void Status(string label, bool ok)
    {
        var old = GUI.color;
        GUI.color = ok ? Color.green : new Color(1f, 0.6f, 0.3f);
        EditorGUILayout.LabelField((ok ? "OK       " : "MISSING  ") + label);
        GUI.color = old;
    }

    void Run(System.Action<StringBuilder> action)
    {
        var sb = new StringBuilder();
        try { action(sb); }
        catch (System.Exception e) { sb.AppendLine("ERROR: " + e); }
        log = sb + "\n" + log;
        Debug.Log("[Juice]\n" + sb);
        Repaint();
    }

    // ------------------------------------------------------------------ 1. assets
    static void CreateAssets(StringBuilder sb)
    {
        LoadOrCreateParticleMaterial(sb);
        LoadOrCreateProfile(sb);
        AssetDatabase.SaveAssets();
    }

    static void EnsureFolder()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Juice");
    }

    static Material LoadOrCreateParticleMaterial(StringBuilder sb)
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ParticleMat);
        if (mat) return mat;
        EnsureFolder();
        var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (!sh) { sb.AppendLine("! URP Particles/Unlit shader not found (is URP installed?)"); return null; }
        mat = new Material(sh) { name = "FxParticle" };
        // same settings the URP material inspector applies for Surface Type = Transparent, Blend = Alpha
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        AssetDatabase.CreateAsset(mat, ParticleMat);
        sb.AppendLine("+ created " + ParticleMat + "  (if particles look opaque: set Surface Type = Transparent in its inspector)");
        return mat;
    }

    static VolumeProfile LoadOrCreateProfile(StringBuilder sb)
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile) return profile;
        EnsureFolder();
        profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, ProfilePath);

        var bloom = profile.Add<Bloom>(false);
        bloom.threshold.Override(1.0f);
        bloom.intensity.Override(0.5f);
        bloom.scatter.Override(0.5f);
        bloom.highQualityFiltering.Override(false);

        var color = profile.Add<ColorAdjustments>(false);
        color.contrast.Override(10f);
        color.saturation.Override(10f);

        var vig = profile.Add<Vignette>(false);
        vig.intensity.Override(0.25f);
        vig.smoothness.Override(0.4f);

        foreach (var c in new VolumeComponent[] { bloom, color, vig })
            AssetDatabase.AddObjectToAsset(c, profile);
        EditorUtility.SetDirty(profile);
        sb.AppendLine("+ created " + ProfilePath + " (Bloom 1.0/0.5, Color Adjustments, Vignette 0.25)");
        return profile;
    }

    // ------------------------------------------------------------------ 2. flash material
    static void CreateFlashMaterial(StringBuilder sb)
    {
        if (AssetDatabase.LoadAssetAtPath<Material>(FlashMatPath))
        {
            sb.AppendLine("= " + FlashMatPath + " already exists");
            return;
        }
        var sh = Shader.Find(FlashShader);
        if (!sh)
        {
            sb.AppendLine("! Shader '" + FlashShader + "' not found. Create the Shader Graph named exactly SpriteHitFlash,");
            sb.AppendLine("  click Save Asset in the graph window, then press this button again.");
            return;
        }
        EnsureFolder();
        var mat = new Material(sh) { name = "SpriteHitFlash" };
        if (mat.HasProperty("_FlashAmount")) mat.SetFloat("_FlashAmount", 0f);
        else sb.AppendLine("! the graph has no property with reference _FlashAmount (check the Blackboard)");
        if (mat.HasProperty("_FlashColor")) mat.SetColor("_FlashColor", Color.white);
        else sb.AppendLine("! the graph has no property with reference _FlashColor (check the Blackboard)");
        AssetDatabase.CreateAsset(mat, FlashMatPath);
        AssetDatabase.SaveAssets();
        sb.AppendLine("+ created " + FlashMatPath);
    }

    static Material FlashMaterial() => AssetDatabase.LoadAssetAtPath<Material>(FlashMatPath);

    // ------------------------------------------------------------------ HitFlash on characters
    // Adds HitFlash and the flash material to every Player (Health), Beetle, Boar, Boss and Wisp under root.
    static int ApplyFlash(GameObject root, StringBuilder sb)
    {
        var mat = FlashMaterial();
        int changed = 0;
        changed += FlashFor(root.GetComponentsInChildren<Health>(true), mat, sb);
        changed += FlashFor(root.GetComponentsInChildren<BeetlePatroller>(true), mat, sb);
        changed += FlashFor(root.GetComponentsInChildren<BoarCharger>(true), mat, sb);
        changed += FlashFor(root.GetComponentsInChildren<Boss>(true), mat, sb);
        changed += FlashFor(root.GetComponentsInChildren<WispShooter>(true), mat, sb);
        return changed;
    }

    static int FlashFor<T>(T[] found, Material mat, StringBuilder sb) where T : Component
    {
        int changed = 0;
        foreach (var c in found)
        {
            var sr = c.GetComponent<SpriteRenderer>();
            if (!sr)
            {
                sb.AppendLine("! " + c.name + " (" + typeof(T).Name + "): no SpriteRenderer on the same object. " +
                              "Add HitFlash on the sprite object by hand and call it from the script.");
                continue;
            }
            if (!c.GetComponent<HitFlash>())
            {
                Undo.AddComponent<HitFlash>(c.gameObject);
                sb.AppendLine("+ HitFlash on " + c.name);
                changed++;
            }
            if (mat && sr.sharedMaterial != mat)
            {
                Undo.RecordObject(sr, "Flash material");
                sr.sharedMaterial = mat;
                PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                EditorUtility.SetDirty(sr);
                changed++;
            }
        }
        return changed;
    }

    // ------------------------------------------------------------------ 3. prefabs
    static void SetupPrefabs(StringBuilder sb)
    {
        if (!FlashMaterial()) sb.AppendLine("! no SpriteHitFlash material yet: HitFlash will be added, but run step 2 and then this step again to assign the material");
        int saved = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var tmp = new StringBuilder();
                int n = ApplyFlash(root, tmp);
                if (n > 0)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    sb.AppendLine("prefab " + path + "\n" + tmp);
                    saved++;
                }
                else if (tmp.Length > 0) sb.Append(tmp);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        AssetDatabase.SaveAssets();
        sb.AppendLine("prefabs changed: " + saved);
    }

    // ------------------------------------------------------------------ 4. open scene
    static void SetupOpenScene(StringBuilder sb)
    {
        var scene = SceneManager.GetActiveScene();
        sb.AppendLine("== scene: " + scene.name);

        var mat = LoadOrCreateParticleMaterial(sb);
        var profile = LoadOrCreateProfile(sb);

        // Volume
        var vol = Object.FindFirstObjectByType<Volume>(FindObjectsInactive.Include);
        if (!vol)
        {
            var go = new GameObject("Global Volume");
            Undo.RegisterCreatedObjectUndo(go, "Add Global Volume");
            vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
            sb.AppendLine("+ Global Volume added");
        }
        else if (!vol.sharedProfile)
        {
            Undo.RecordObject(vol, "Volume profile");
            vol.sharedProfile = profile;
            sb.AppendLine("+ assigned profile to existing Volume");
        }
        else sb.AppendLine("= kept existing Volume '" + vol.name + "' with its profile (needs Bloom/Color/Vignette overrides)");

        // JuiceManager
        var jm = Object.FindFirstObjectByType<JuiceManager>(FindObjectsInactive.Include);
        if (!jm)
        {
            var go = new GameObject("JuiceManager");
            Undo.RegisterCreatedObjectUndo(go, "Add JuiceManager");
            jm = go.AddComponent<JuiceManager>();
            sb.AppendLine("+ JuiceManager added");
        }
        var so = new SerializedObject(jm);
        so.FindProperty("particleMaterial").objectReferenceValue = mat;
        so.FindProperty("volume").objectReferenceValue = vol;
        so.ApplyModifiedProperties();

        // Cameras: post-processing is OFF in the project's scenes
        int cams = 0;
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!cam.CompareTag("MainCamera")) continue;
            var data = cam.GetUniversalAdditionalCameraData();
            if (!data.renderPostProcessing)
            {
                Undo.RecordObject(data, "Enable post processing");
                data.renderPostProcessing = true;
                EditorUtility.SetDirty(data);
                cams++;
            }
        }
        sb.AppendLine("+ post-processing enabled on " + cams + " camera(s)");

        // HitFlash on scene objects
        int n = 0;
        foreach (var root in scene.GetRootGameObjects()) n += ApplyFlash(root, sb);

        EditorSceneManager.MarkSceneDirty(scene);
        sb.AppendLine("scene changes: " + n + " (save the scene with Ctrl+S)");
    }

    // ------------------------------------------------------------------ 5. all scenes
    static void SetupAllScenes(StringBuilder sb)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) { sb.AppendLine("cancelled"); return; }
        string original = SceneManager.GetActiveScene().path;

        SetupPrefabs(sb);

        foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!Path.GetFileNameWithoutExtension(path).StartsWith("Level")) continue;
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            SetupOpenScene(sb);
            EditorSceneManager.SaveScene(scene);
        }
        if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        sb.AppendLine("done: Level scenes saved");
    }

    // ------------------------------------------------------------------ check
    static void CheckOpenScene(StringBuilder sb)
    {
        var scene = SceneManager.GetActiveScene();
        sb.AppendLine("== check: " + scene.name);

        sb.AppendLine(Object.FindFirstObjectByType<JuiceManager>(FindObjectsInactive.Include) ? "OK  JuiceManager" : "MISSING  JuiceManager");

        var vol = Object.FindFirstObjectByType<Volume>(FindObjectsInactive.Include);
        if (!vol || !vol.sharedProfile) sb.AppendLine("MISSING  Volume with profile");
        else
        {
            sb.AppendLine("OK  Volume '" + vol.name + "'");
            sb.AppendLine(vol.sharedProfile.Has<Bloom>() ? "OK  Bloom" : "MISSING  Bloom");
            sb.AppendLine(vol.sharedProfile.Has<ColorAdjustments>() ? "OK  Color Adjustments" : "MISSING  Color Adjustments");
            sb.AppendLine(vol.sharedProfile.Has<Vignette>() ? "OK  Vignette" : "MISSING  Vignette");
        }

        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (cam.CompareTag("MainCamera"))
                sb.AppendLine((cam.GetUniversalAdditionalCameraData().renderPostProcessing ? "OK  " : "MISSING  ") + "camera post-processing on " + cam.name);

        int total = 0, withFlash = 0;
        foreach (var root in scene.GetRootGameObjects())
            foreach (var h in root.GetComponentsInChildren<Health>(true)) { total++; if (h.GetComponent<HitFlash>()) withFlash++; }
        sb.AppendLine("Health objects with HitFlash: " + withFlash + "/" + total);
        sb.AppendLine(FlashMaterial() ? "OK  SpriteHitFlash material exists" : "MISSING  SpriteHitFlash material (step 2)");
    }
}
#endif
