using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ProfileSettings : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider sfxSlider;   // assigned by Tools > Apply Game Fixes
    public AudioSource bgSound;

    // pull everything saved back out on start
    void Start()
    {
        float saved = 1f;
        if (SaveManager.Instance != null && SaveManager.Instance.Data != null)
            saved = SaveManager.Instance.Data.musicVolume;
        volumeSlider.SetValueWithoutNotify(saved);
        if (sfxSlider != null)
        {
            float sfx = 1f;
            if (SaveManager.Instance != null && SaveManager.Instance.Data != null)
                sfx = SaveManager.Instance.Data.sfxVolume;
            sfxSlider.SetValueWithoutNotify(sfx);
        }
    }

    // the name input field
    public void SaveName(string value)
    {
        PlayerPrefs.SetString("PlayerName", value);
    }

    // the colour dropdown
    public void SaveColor(int index)
    {
        PlayerPrefs.SetInt("PlayerColor", index);
    }

    // the Fullscreen checkbox
    public void SetFullscreen(bool isOn)
    {
        Screen.fullScreen = isOn;
        PlayerPrefs.SetInt("Fullscreen", isOn ? 1 : 0);
    }

    // the Music checkbox
    public void SetMusic(bool isOn)
    {
        bgSound.mute = !isOn;
        PlayerPrefs.SetInt("Music", isOn ? 1 : 0);
    }

    // the Reset button
    public void ResetAll()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }
}