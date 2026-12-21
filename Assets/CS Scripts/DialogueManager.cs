using System.Collections;
using UnityEngine;
using TMPro;
using FMODUnity;

public class DialogueManager : MonoBehaviour
{
    // One shared manager that any script can reach with DialogueManager.Instance.
    // "static" means it belongs to the class, not to one object, so there is only one.
    public static DialogueManager Instance;

    // True while someone is talking. Other scripts can check it.
    public static bool IsTalking;

    // The box behind the text. It is hidden when nobody is talking.
    public GameObject panel;

    // The text that shows the line.
    public TMP_Text textBox;

    // The default blip (your mc's voice). Pick event:/Dialogue/Blip in the Inspector.
    public EventReference blipSound;

    // Seconds between letters. 0.04 means 1 / 0.04 = 25 letters per second.
    public float letterDelay = 0.04f;

    // The blip used by the line that is playing right now.
    EventReference currentVoice;

    // The lines of the current conversation.
    string[] lines;

    // Which line we are on. The first line is 0.
    int index;

    // True while the letters are still appearing.
    bool typing;

    // The frame number when the conversation started (see Update).
    int startFrame;

    void Awake()
    {
        // Keep the first manager. A copy loaded with another scene destroys itself,
        // so there is never more than one.
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        // Keep this object alive when a new scene loads.
        DontDestroyOnLoad(gameObject);
    }

    // Normal version. Uses the default blip (your mc's voice).
    // "params" lets you write Say("one line") or Say("line 1", "line 2", "line 3").
    public void Say(params string[] newLines)
    {
        Say(blipSound, newLines);
    }

    // Version that picks a voice, for other characters.
    public void Say(EventReference voice, string[] newLines)
    {
        currentVoice = voice;
        lines = newLines;
        index = 0;
        IsTalking = true;
        panel.SetActive(true);

        // Remember this frame number, so Update can ignore it.
        startFrame = Time.frameCount;

        // Stop any line that is still typing, then type the first line.
        StopAllCoroutines();
        StartCoroutine(Type(lines[0]));
    }

    void Update()
    {
        // Nothing to do when nobody is talking.
        if (!IsTalking) return;

        // Ignore the frame that started the dialogue.
        // Otherwise the same E press that opened it would also skip the first line.
        if (Time.frameCount == startFrame) return;

        // Everything below happens only when E is pressed.
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (typing)
        {
            // E while typing: stop the typing and show the whole line now.
            StopAllCoroutines();
            textBox.maxVisibleCharacters = 9999;
            typing = false;
        }
        else if (index < lines.Length - 1)
        {
            // E after a line: go to the next line.
            // lines.Length - 1 is the number of the last line (counting starts at 0).
            index++;
            StartCoroutine(Type(lines[index]));
        }
        else
        {
            // E after the last line: close the box.
            StartCoroutine(Close());
        }
    }

    // A coroutine can wait between steps. This one reveals one letter at a time.
    IEnumerator Type(string line)
    {
        typing = true;

        // Put the whole line in the text box, but show none of it yet.
        textBox.text = line;
        textBox.maxVisibleCharacters = 0;

        for (int i = 0; i < line.Length; i++)
        {
            // Letter i is the (i + 1)th letter, because i starts at 0.
            // So i + 1 is how many letters should be visible.
            textBox.maxVisibleCharacters = i + 1;

            // Blip only for letters and numbers, not spaces or punctuation.
            // i % 2 is the remainder after dividing i by 2. It is 0 when i is even,
            // so the blip plays on letters 1, 3, 5... (every second letter).
            // The last check skips the blip if no voice is set, so there is no error.
            if (char.IsLetterOrDigit(line[i]) && i % 2 == 0 && !currentVoice.IsNull) RuntimeManager.PlayOneShot(currentVoice);

            // Wait before the next letter.
            yield return new WaitForSeconds(letterDelay);
        }

        typing = false;
    }

    IEnumerator Close()
    {
        panel.SetActive(false);

        // Wait one frame, so the E press that closed the box
        // can't instantly start the dialogue again.
        yield return null;
        IsTalking = false;
    }
}