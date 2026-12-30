using FMODUnity;
using UnityEngine;

[System.Serializable]
public struct EasterEggLine
{
    [TextArea] public string text;
    [Range(1, 100)] public int weight;
}

// Triggers weighted player inner-monologue dialogue lines or FMOD audio when pressing A
public class PlayerEasterEgg : MonoBehaviour
{
    [Header("Easter Egg Settings")]
    [Range(0f, 1f)] public float easterEggChance = 0.25f;
    public EasterEggLine[] easterEggLines = new EasterEggLine[]
    {
        new EasterEggLine { text = "...", weight = 50 },
        new EasterEggLine { text = "Still nothing.", weight = 35 },
        new EasterEggLine { text = "Wait... why did you press A?", weight = 20 },
        new EasterEggLine { text = "Hey! Get out of my head!", weight = 1 }
    };

    [SerializeField] private EventReference playerSpeakEvent;
    [SerializeField] private float playerSpeakCooldown = 0.5f;

    private PlayerHealth playerHealth;
    private PlayerAbilities abilities;
    private float nextSpeakTime;
    private int lastEasterEggIndex = -1;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        abilities = GetComponent<PlayerAbilities>();
    }

    private void Update()
    {
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;
        if (playerHealth != null && playerHealth.IsDead) return;
        if (abilities != null && abilities.IsDashing) return;

        // Roll chance to trigger an easter egg line on A key press
        if (Input.GetKeyDown(KeyCode.A) && Time.time >= nextSpeakTime)
        {
            nextSpeakTime = Time.time + playerSpeakCooldown;

            if (Random.value <= easterEggChance)
            {
                if (DialogueManager.Instance != null && easterEggLines != null && easterEggLines.Length > 0)
                {
                    int pickedIndex = PickWeightedEasterEggIndex();
                    if (pickedIndex >= 0)
                    {
                        lastEasterEggIndex = pickedIndex;
                        DialogueManager.Instance.SayAsPlayer(easterEggLines[pickedIndex].text);
                        return;
                    }
                }
                else if (!playerSpeakEvent.IsNull)
                {
                    RuntimeManager.PlayOneShot(playerSpeakEvent, transform.position);
                }
            }
        }
    }

    // Selects a weighted random index while avoiding consecutive repeats
    private int PickWeightedEasterEggIndex()
    {
        int totalWeight = 0;
        for (int i = 0; i < easterEggLines.Length; i++)
        {
            if (easterEggLines.Length > 1 && i == lastEasterEggIndex) continue;
            totalWeight += Mathf.Max(1, easterEggLines[i].weight);
        }

        if (totalWeight <= 0) return 0;

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        for (int i = 0; i < easterEggLines.Length; i++)
        {
            if (easterEggLines.Length > 1 && i == lastEasterEggIndex) continue;
            cumulative += Mathf.Max(1, easterEggLines[i].weight);
            if (roll < cumulative) return i;
        }

        return 0;
    }
}
