using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonManager : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] int sceneIndex;

    [SerializeField] bool isLevel1 = false;
    [SerializeField] bool isLevel3 = false;

    public void RetryLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        if(isLevel1 == true)
        {
            GameState.instance.Reset();
            PlayerStats.instance.Reset();
        }
        else
        {
            GameState.instance.ResetToCheckpoint();
            PlayerStats.instance.ResetToCheckpoint();
        }

            Time.timeScale = 1f;
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;

        if (isLevel3)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void goToMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
    public void NextLevel()
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
