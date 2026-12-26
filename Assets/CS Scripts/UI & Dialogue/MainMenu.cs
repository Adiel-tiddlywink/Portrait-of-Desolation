using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Clear UI focus before unloading the menu scene
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        SceneManager.LoadScene("SceneGameBegin");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
