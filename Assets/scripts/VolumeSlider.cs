using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    public enum Channel { Music, Sfx }
    [SerializeField] private Channel channel;
    private Slider slider;

    private void Awake() { slider = GetComponent<Slider>(); }

    private void OnEnable()
    {
        slider.onValueChanged.RemoveListener(OnChanged);

        float saved = 1f;
        if (SaveManager.Instance != null && SaveManager.Instance.Data != null)
        {
            saved = channel == Channel.Music
                ? SaveManager.Instance.Data.musicVolume
                : SaveManager.Instance.Data.sfxVolume;
        }
        slider.SetValueWithoutNotify(saved);
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnDisable() { slider.onValueChanged.RemoveListener(OnChanged); }

    private void OnChanged(float v)
    {
        if (MusicManager.Instance == null) return;
        if (channel == Channel.Music) MusicManager.Instance.SetMusicVolume(v);
        else MusicManager.Instance.SetSfxVolume(v);
    }
}