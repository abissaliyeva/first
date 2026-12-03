using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuButtons : MonoBehaviour
{
    public void Play(){
        int currentLevelIndex = GameSession.levelIndex;
        if (currentLevelIndex < LevelLoader.LevelCount)
        {
            SceneManager.LoadScene(currentLevelIndex + 1);
        }
        else
        {
            Debug.LogWarning("No more levels to load. Current level index: " + currentLevelIndex);
        }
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
    
    public AudioSource bgSound;

    public void SetVolume(float value)
    {
        bgSound.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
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
