using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        SceneManager.LoadScene("Personal Game");
    }
    // Closes the game. It does nothing inside the editor.
    public void QuitGame()
    {
        Application.Quit();
    }
}
