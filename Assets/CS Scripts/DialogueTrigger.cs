using FMODUnity;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    // The lines this object says. Each entry is one line, and E goes to the next.
    // [TextArea] makes each entry a bigger box in the Inspector.
    [TextArea] public string[] lines;

    // Optional voice. Leave it empty to use the default (mc) blip.
    public EventReference voice;

    // Tick this to talk automatically when the player walks in (only once).
    public bool startAutomatically;

    // True only while the player is standing in the trigger area.
    bool playerInRange;

    // True after the automatic dialogue has played once.
    bool hasTalked;

    void Update()
    {
        // Press E while close, but only if nobody is already talking.
        // The "!" in front means "not", so !IsTalking means "nobody is talking".
        if (playerInRange && !startAutomatically && !DialogueManager.IsTalking && Input.GetKeyDown(KeyCode.E)) Talk();
    }

    void Talk()
    {
        // Stop with a clear message if there is no dialogue box in the scene.
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("No DialogueManager found. Is the DialogueSystem in this scene?");
            return;
        }

        // Use the default blip if no voice is set, otherwise use this object's voice.
        if (voice.IsNull) DialogueManager.Instance.Say(lines);
        else DialogueManager.Instance.Say(voice, lines);
    }

    // Unity calls this when something enters the trigger area.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player counts.
        if (!other.CompareTag("Player")) return;
        playerInRange = true;

        // Automatic mode: talk right away, but only the first time.
        if (startAutomatically && !hasTalked)
        {
            hasTalked = true;
            Talk();
        }
    }

    // Unity calls this when something leaves the trigger area.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}