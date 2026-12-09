using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;
    TMP_Text label;

    void Awake()     { label = GetComponent<TMP_Text>(); }
    void OnEnable()  { Loc.Changed += Refresh; Refresh(); }
    void Start()     { Refresh(); }
    void OnDisable() { Loc.Changed -= Refresh; }

    void Refresh()
    {
        if (label && !string.IsNullOrEmpty(key)) label.text = Loc.T(key);
    }
}