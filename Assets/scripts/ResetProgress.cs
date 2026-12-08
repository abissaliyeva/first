using TMPro;
using UnityEngine;
using UnityEngine.UI;

// ResetGame() is the method the Reset button already calls.
// It now opens a confirm panel; the save is wiped only when the player taps "Yes".
// If no panel is assigned in the Inspector, a simple one is built in code.
public class ResetProgress : MonoBehaviour
{
    [SerializeField] private LevelSelectButton[] levelButtons;
    [SerializeField] private GameObject confirmPanel;   // optional: your own panel

    private GameObject generatedCanvas;

    public void ResetGame()
    {
        if (confirmPanel == null)
            confirmPanel = BuildConfirmPanel();

        confirmPanel.SetActive(true);
    }

    // Wire this to the "Yes" button if you build your own panel.
    public void ConfirmReset()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager is missing!");
            return;
        }

        SaveManager.Instance.ResetProgress();
        GameSession.levelIndex = 0;

        // sliders go back to the default volume
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ApplySavedVolumes();
        }

        foreach (LevelSelectButton button in levelButtons)
        {
            if (button != null)
                button.Refresh();
        }

        CancelReset();
        Debug.Log("Game progress reset successfully!");
    }

    // Wire this to the "No" button if you build your own panel.
    public void CancelReset()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }

    private GameObject BuildConfirmPanel()
    {
        generatedCanvas = new GameObject("ResetConfirmCanvas");
        var canvas = generatedCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        var scaler = generatedCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;
        generatedCanvas.AddComponent<GraphicRaycaster>();

        // dark overlay that blocks taps behind the panel
        GameObject root = MakeRect("Overlay", generatedCanvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        GameObject box = MakeRect("Box", root.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000f, 520f));
        box.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.16f, 1f);

        MakeText("Message", box.transform, "Reset all progress?\nLevels, stars and settings will be erased.",
                 new Vector2(0f, 110f), new Vector2(900f, 220f), 48);

        MakeButton("Yes", box.transform, "Yes", new Vector2(-240f, -150f), new Color(0.75f, 0.2f, 0.2f), ConfirmReset);
        MakeButton("No", box.transform, "No", new Vector2(240f, -150f), new Color(0.25f, 0.45f, 0.3f), CancelReset);

        root.SetActive(false);
        return root;
    }

    private static GameObject MakeRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        if (anchorMin == Vector2.zero && anchorMax == Vector2.one)
        {
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.sizeDelta = size;
        }
        return go;
    }

    private static void MakeText(string name, Transform parent, string text, Vector2 pos, Vector2 size, float fontSize)
    {
        GameObject go = MakeRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }

    private static void MakeButton(string name, Transform parent, string label, Vector2 pos, Color color, UnityEngine.Events.UnityAction onClick)
    {
        // 360 x 150 in the 1920 x 1080 reference: bigger than the 120 x 120 minimum touch size
        GameObject go = MakeRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(360f, 150f));
        var img = go.AddComponent<Image>();
        img.color = color;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(onClick);
        go.AddComponent<UIButtonSound>();
        MakeText("Label", go.transform, label, Vector2.zero, new Vector2(360f, 150f), 56);
    }
}
