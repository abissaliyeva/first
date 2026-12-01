using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    float fps;
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Spawn()
    {
        if (FindFirstObjectByType<FpsCounter>() != null) return;
        var go = new GameObject("FpsCounter");
        go.AddComponent<FpsCounter>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        float cur = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        fps = Mathf.Lerp(fps, cur, 0.1f);
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(Screen.height * 0.035f) };
            style.normal.textColor = Color.white;
        }
        float h = Screen.height * 0.07f;
        float w = Screen.width * 0.22f;
        GUI.Label(new Rect(10, 10, w, h), "FPS " + Mathf.RoundToInt(fps), style);
        if (GUI.Button(new Rect(10, 10 + h, w, h), "FX: " + (JuiceManager.Enabled ? "ON" : "OFF"), style))
            JuiceManager.SetEnabled(!JuiceManager.Enabled);
    }
}
