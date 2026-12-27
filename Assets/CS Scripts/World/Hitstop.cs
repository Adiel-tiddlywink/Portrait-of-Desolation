using System.Collections;
using UnityEngine;

public class Hitstop : MonoBehaviour
{
    public static Hitstop Instance;
    private bool isFrozen;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // Freezes gameplay for a tiny fraction of a second (e.g., 0.035s = ~2 frames at 60fps)
    public void Freeze(float duration = 0.035f)
    {
        if (isFrozen || PauseMenu.IsGamePaused) return;
        StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;
        float originalTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // WaitForSecondsRealtime works even while Time.timeScale is 0
        yield return new WaitForSecondsRealtime(duration);

        // Restore time only if the player didn't open the pause menu during the freeze
        if (!PauseMenu.IsGamePaused)
        {
            Time.timeScale = originalTimeScale;
        }

        isFrozen = false;
    }
}
