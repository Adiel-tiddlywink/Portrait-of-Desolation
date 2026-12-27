using FMODUnity;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [TextArea] public string[] lines;
    public EventReference voice; // falls back to default blip if left empty
    public bool startAutomatically;

    bool playerInRange;
    bool hasTalked;

    void Update()
    {
        if (PauseMenu.IsGamePaused) return;

        if (playerInRange && !startAutomatically && !DialogueManager.IsTalking && Input.GetKeyDown(KeyCode.UpArrow)) Talk();
    }

    void Talk()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("No DialogueManager found. Is the DialogueSystem in this scene?");
            return;
        }

        if (voice.IsNull) DialogueManager.Instance.Say(lines);
        else DialogueManager.Instance.Say(voice, lines);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;

        if (startAutomatically && !hasTalked)
        {
            hasTalked = true;
            Talk();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}
