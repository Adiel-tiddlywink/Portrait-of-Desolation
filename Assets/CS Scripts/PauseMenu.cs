using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    // True while the game is paused. Static so other scripts (like PlayerMovement) can check it.
    public static bool GameIsPaused = false;

    [Header("UI Panels")]
    // The pause menu container object to show and hide.
    public GameObject pauseMenuUI;

    // Controls transparency and click blocking so the pause screen fades smoothly.
    public CanvasGroup pauseCanvasGroup;

    // Optional HUD element (like HealthBar) to hide while the pause screen is open.
    public GameObject hudToHide;

    [Header("Navigation & Polish")]
    // Which button gets highlighted automatically when pausing (usually ResumeButton).
    public GameObject firstSelectedButton;

    // How fast (in seconds) the pause screen fades in and out.
    public float fadeDuration = 0.15f;

    [Header("Hollow Knight Selection Pointers")]
    // The left ">" and right "<" pointers that glide next to the active menu option.
    public RectTransform leftPointer;
    public RectTransform rightPointer;

    // Fallback distance from button center if a button has no TextMeshPro label.
    public float pointerPadding = 140f;

    // Extra breathing room (in pixels) between the edge of the word and the pointers.
    public float pointerExtraSpacing = 55f;

    // How quickly the pointers glide to the newly selected button.
    public float pointerGlideSpeed = 18f;

    // Tracks the active fade coroutine so overlapping fades never fight each other.
    private Coroutine fadeCoroutine;

    void Start()
    {
        // Make sure the pause menu starts hidden when the scene loads.
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseCanvasGroup != null) pauseCanvasGroup.alpha = 0f;
    }

    void Update()
    {
        // Escape pauses the game, or resumes if already paused.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused) Resume();
            else Pause();
        }

        if (GameIsPaused)
        {
            // If clicking empty background space cleared the selected button, re-select Resume
            // so keyboard arrow navigation never gets stuck.
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && firstSelectedButton != null)
            {
                EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            }

            // Smoothly slide the pointers toward whichever button is currently selected.
            UpdateSelectionPointers();
        }
    }

    // Measures the rendered width of a button's text so pointers hug short and long words equally.
    private float GetDynamicPadding(GameObject target)
    {
        TextMeshProUGUI tmp = target.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.ForceMeshUpdate();
            float halfWidth = tmp.preferredWidth * 0.5f * target.transform.lossyScale.x;
            return halfWidth + pointerExtraSpacing;
        }
        return pointerPadding;
    }

    // Glides the left and right pointers toward the currently highlighted button using unscaled time.
    private void UpdateSelectionPointers()
    {
        if (EventSystem.current == null) return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null) return;

        RectTransform targetRect = selected.GetComponent<RectTransform>();
        if (targetRect == null) return;

        float dynamicPad = GetDynamicPadding(selected);

        // Use unscaledDeltaTime because normal game time (Time.timeScale) is frozen at 0.
        float step = pointerGlideSpeed * Time.unscaledDeltaTime;

        if (leftPointer != null)
        {
            Vector3 leftTarget = new Vector3(
                targetRect.position.x - dynamicPad,
                targetRect.position.y,
                targetRect.position.z
            );
            leftPointer.position = Vector3.Lerp(leftPointer.position, leftTarget, step);
        }

        if (rightPointer != null)
        {
            Vector3 rightTarget = new Vector3(
                targetRect.position.x + dynamicPad,
                targetRect.position.y,
                targetRect.position.z
            );
            rightPointer.position = Vector3.Lerp(rightPointer.position, rightTarget, step);
        }
    }

    // Unfreezes time, restores the HUD, and fades out the pause menu.
    public void Resume()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;

        if (hudToHide != null) hudToHide.SetActive(true);

        // Deselect UI buttons so pressing Space to jump doesn't re-click a button.
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeMenu(false));
    }

    // Freezes game time, hides the HUD, fades in the pause menu, and focuses Resume.
    void Pause()
    {
        Time.timeScale = 0f;
        GameIsPaused = true;

        if (hudToHide != null) hudToHide.SetActive(false);

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeMenu(true));

        // Force UI layout refresh so text widths are accurate on frame 1.
        Canvas.ForceUpdateCanvases();

        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            SnapPointersTo(firstSelectedButton);
        }
    }

    // Instantly places pointers on the initial button so they don't fly across from off-screen.
    private void SnapPointersTo(GameObject target)
    {
        RectTransform targetRect = target.GetComponent<RectTransform>();
        if (targetRect == null) return;

        float dynamicPad = GetDynamicPadding(target);

        if (leftPointer != null)
            leftPointer.position = new Vector3(targetRect.position.x - dynamicPad, targetRect.position.y, targetRect.position.z);

        if (rightPointer != null)
            rightPointer.position = new Vector3(targetRect.position.x + dynamicPad, targetRect.position.y, targetRect.position.z);
    }

    // Smoothly fades CanvasGroup alpha in or out while Time.timeScale is 0.
    private IEnumerator FadeMenu(bool show)
    {
        if (show && pauseMenuUI != null)
            pauseMenuUI.SetActive(true);

        if (pauseCanvasGroup != null)
        {
            float startAlpha = pauseCanvasGroup.alpha;
            float targetAlpha = show ? 1f : 0f;
            float elapsed = 0f;

            pauseCanvasGroup.interactable = show;
            pauseCanvasGroup.blocksRaycasts = show;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                pauseCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                yield return null;
            }

            pauseCanvasGroup.alpha = targetAlpha;
        }

        if (!show && pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    // Unfreezes time, clears UI selection, and returns to the MainMenu scene.
    public void LoadMenu()
    {
        Time.timeScale = 1f;
        GameIsPaused = false;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        SceneManager.LoadScene("MainMenu");
    }

    // Closes the built application (ignored inside the Unity Editor).
    public void QuitGame()
    {
        Application.Quit();
    }
}
