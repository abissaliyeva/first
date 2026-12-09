using UnityEngine;
public class MenuBanner : MonoBehaviour
{
    void Start()     { AdsManager.Instance?.ShowBanner(); }
    void OnDestroy() { AdsManager.Instance?.HideBanner(); }
}