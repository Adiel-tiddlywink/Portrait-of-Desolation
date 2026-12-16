using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // True while the game is paused. Static so other scripts can check it.
    public static bool GameIsPaused = false;

    // The pause menu panel. Drag it in from the Hierarchy.
    public GameObject pauseMenuUI;

    void Update()
    {
        // Escape pauses, or resumes if already paused.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused) Resume();
            else Pause();
        }
    }

    // public, so the Resume button can call it.
    public void Resume()
    {
        pauseMenuUI.SetActive(false);

        // timeScale is how fast game time runs:
        // 1 = normal, 0.5 = half speed, 0 = frozen.
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    // Goes back to the main menu.
    public void LoadMenu()
    {
        // Unfreeze first, or the menu scene starts frozen.
        Time.timeScale = 1f;
        GameIsPaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    // Closes the game. It does nothing inside the editor.
    public void QuitGame()
    {
        Application.Quit();
    }
}