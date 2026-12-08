using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays the click sound on any Button. You do not need to add it by hand:
// AutoAttach() adds it to every Button (even inactive panels) when a scene loads.
[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour, IPointerDownHandler
{
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null &&
            button.IsActive() &&
            button.IsInteractable() &&
            MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayClick();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => AutoAttach();
    }

    private static void AutoAttach()
    {
        foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (b.GetComponent<UIButtonSound>() == null)
                b.gameObject.AddComponent<UIButtonSound>();
        }
    }
}
