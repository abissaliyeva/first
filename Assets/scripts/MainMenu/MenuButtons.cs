using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    // Play continues from the furthest unlocked level (from save.json).
    public void Play()
    {
        int total = 1;
        int unlocked = 1;
        if (SaveManager.Instance != null)
        {
            total = SaveManager.Instance.TotalLevels;
            unlocked = SaveManager.Instance.Data.unlockedLevel;
        }

        GameSession.levelIndex = Mathf.Clamp(unlocked - 1, 0, total - 1);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quitting the game");
        #if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;

        #endif
    }

    public GameObject settingsPanel;

    public void Settings()
    {
        settingsPanel.SetActive(true);
    }

    public void Back()
    {
        settingsPanel.SetActive(false);
    }

    // Slider (0..1) -> mixer in dB + saved in save.json.
    public void SetVolume(float value)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetMusicVolume(value);
    }

    public void SetSfxVolume(float value)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetSfxVolume(value);
    }

    public void OpenPanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void ClosePanel(GameObject panel)
    {
        panel.SetActive(false);
    }
}
