using FMODUnity;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Speaker & Voice")]
    public bool isPlayerThought;
    public string speakerName;
    public EventReference voice; // falls back to playerVoice or default blip if left empty

    [Header("Dialogue Lines")]
    [TextArea] public string[] lines;

    [Header("Trigger Behavior")]
    public bool startAutomatically;
    public bool playOnce = true;

    bool playerInRange;
    bool hasTalked;

    void Update()
    {
        if (PauseMenu.IsGamePaused) return;

        if (playerInRange && !startAutomatically && !DialogueManager.IsTalking && Input.GetKeyDown(KeyCode.UpArrow))
        {
            Talk();
        }
    }

    public void Talk()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("No DialogueManager found. Is the DialogueSystem in this scene?");
            return;
        }

        if (isPlayerThought)
            DialogueManager.Instance.SayAsPlayer(lines);
        else
            DialogueManager.Instance.Say(voice, lines, speakerName);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;

        if (startAutomatically && (!playOnce || !hasTalked))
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
