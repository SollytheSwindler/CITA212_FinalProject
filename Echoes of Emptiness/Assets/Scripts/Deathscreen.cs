using UnityEngine;
using UnityEngine.SceneManagement;

public class Deathscreen : MonoBehaviour
{
    public static Deathscreen Instance;
    public GameObject gameOverPanel;
    
    void Awake()
    {
        Instance = this;
    }

    public void EndGameDeathScreen()
    {
        Time.timeScale = 0f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }
    
    public void LoadFromLastSave()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Portal Room");
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
