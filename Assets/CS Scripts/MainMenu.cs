using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Loads the game scene. The name must match the scene file exactly.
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