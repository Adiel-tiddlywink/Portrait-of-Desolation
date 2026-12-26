using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    public static bool IsGamePaused { get; private set; }

    [Header("UI Panels")]
    public GameObject pauseMenuUI;
    public CanvasGroup pauseCanvasGroup;
    public GameObject hudToHide;

    [Header("Navigation & Polish")]
    public GameObject firstSelectedButton;
    public float fadeDuration = 0.15f;

    [Header("Selection Pointers")]
    public RectTransform leftPointer;
    public RectTransform rightPointer;
    public float pointerPadding = 140f;
    public float pointerExtraSpacing = 55f;
    public float pointerGlideSpeed = 18f;

    private Coroutine fadeCoroutine;

    private void Start()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (pauseCanvasGroup != null) pauseCanvasGroup.alpha = 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsGamePaused) Resume();
            else Pause();
        }

        if (IsGamePaused)
        {
            // Restore focus if the player clicks empty space so keyboard navigation keeps working
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && firstSelectedButton != null)
            {
                EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            }

            UpdateSelectionPointers();
        }
    }

    private float GetDynamicPadding(GameObject target)
    {
        TextMeshProUGUI textComponent = target.GetComponentInChildren<TextMeshProUGUI>();
        if (textComponent != null)
        {
            textComponent.ForceMeshUpdate();
            float halfWidth = textComponent.preferredWidth * 0.5f * target.transform.lossyScale.x;
            return halfWidth + pointerExtraSpacing;
        }
        return pointerPadding;
    }

    private void UpdateSelectionPointers()
    {
        if (EventSystem.current == null) return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null) return;

        RectTransform targetRect = selected.GetComponent<RectTransform>();
        if (targetRect == null) return;

        float dynamicPad = GetDynamicPadding(selected);

        // Use unscaledDeltaTime so pointer animations still run while Time.timeScale is 0
        float step = pointerGlideSpeed * Time.unscaledDeltaTime;

        if (leftPointer != null)
        {
            Vector3 leftTarget = new Vector3(targetRect.position.x - dynamicPad, targetRect.position.y, targetRect.position.z);
            leftPointer.position = Vector3.Lerp(leftPointer.position, leftTarget, step);
        }

        if (rightPointer != null)
        {
            Vector3 rightTarget = new Vector3(targetRect.position.x + dynamicPad, targetRect.position.y, targetRect.position.z);
            rightPointer.position = Vector3.Lerp(rightPointer.position, rightTarget, step);
        }
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        IsGamePaused = false;

        if (hudToHide != null) hudToHide.SetActive(true);

        // Clear selected UI button so pressing Space to jump doesn't re-click a menu button
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeMenu(false));
    }

    private void Pause()
    {
        Time.timeScale = 0f;
        IsGamePaused = true;

        if (hudToHide != null) hudToHide.SetActive(false);

        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeMenu(true));

        // Force canvas refresh so TMP text widths are accurate before snapping pointers
        Canvas.ForceUpdateCanvases();

        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            SnapPointersTo(firstSelectedButton);
        }
    }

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

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        IsGamePaused = false;
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
