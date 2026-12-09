using UnityEngine;

public class LanguageSwitcher : MonoBehaviour
{
    public void SetLanguage(string code) { Loc.Set(code); }
}