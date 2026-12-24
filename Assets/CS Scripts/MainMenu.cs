using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    // Clears UI button focus so nothing stays selected during unload, then loads the game scene.
    public void PlayGame()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        SceneManager.LoadScene("SceneGameBegin");
    }

    // Closes the game. It does nothing inside the editor.
    public void QuitGame()
    {
        Application.Quit();
    }
}
