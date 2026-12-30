using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

// Handles main menu scene loading, save slot selection, and quitting
public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    public string gameSceneName = "SceneGameBegin";

    // Starts the game using the currently active slot
    public void PlayGame()
    {
        ContinueSlot(SaveManager.Instance != null ? SaveManager.Instance.activeSlot : 0);
    }

    // Loads a specific save slot (0, 1, or 2) and opens the game scene
    public void ContinueSlot(int slotIndex)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.enableSaving = true;
            SaveManager.Instance.LoadGame(slotIndex);
        }

        SceneManager.LoadScene(gameSceneName);
    }

    // Deletes the save file for a specific slot (0, 1, or 2)
    public void DeleteSlot(int slotIndex)
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.activeSlot = slotIndex;
            SaveManager.Instance.DeleteSaveFile();
        }
    }

    // Closes the built application (ignored inside the Unity Editor)
    public void QuitGame()
    {
        Application.Quit();
    }
}
