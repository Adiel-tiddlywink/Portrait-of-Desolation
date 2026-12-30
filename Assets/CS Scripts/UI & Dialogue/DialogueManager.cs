using System.Collections;
using UnityEngine;
using TMPro;
using FMODUnity;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static bool IsTalking;

    [Header("UI References")]
    public GameObject panel;
    public TMP_Text textBox;
    public TMP_Text speakerNameText; // Optional: leave empty if you don't have a name label yet

    [Header("Voices")]
    public EventReference blipSound;
    public EventReference playerVoice;

    [Header("Inner Monologue Style")]
    public string playerSpeakerName = ""; // Leave blank to hide the name tag during thoughts
    public Color normalTextColor = Color.white;
    public Color thoughtTextColor = new Color(0.82f, 0.88f, 1f, 1f);
    public float letterDelay = 0.04f;

    EventReference currentVoice;
    string[] lines;
    int index;
    bool typing;
    bool isThoughtActive;
    int startFrame;
    int currentPageEndChar;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        IsTalking = false;
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Say(params string[] newLines)
    {
        StartDialogue(blipSound, "", false, newLines);
    }

    public void Say(EventReference voice, string[] newLines, string speakerName = "")
    {
        StartDialogue(voice.IsNull ? blipSound : voice, speakerName, false, newLines);
    }

    // Plays inner monologue using PlayerVoice, italic text, and thought tint
    public void SayAsPlayer(params string[] newLines)
    {
        EventReference voiceToUse = playerVoice.IsNull ? blipSound : playerVoice;
        StartDialogue(voiceToUse, playerSpeakerName, true, newLines);
    }

    private void StartDialogue(EventReference voice, string speakerName, bool isThought, string[] newLines)
    {
        currentVoice = voice;
        lines = newLines;
        index = 0;
        isThoughtActive = isThought;
        IsTalking = true;
        panel.SetActive(true);
        startFrame = Time.frameCount;

        // Apply inner monologue vs normal NPC text styling
        if (textBox != null)
        {
            textBox.fontStyle = isThought ? FontStyles.Italic : FontStyles.Normal;
            textBox.color = isThought ? thoughtTextColor : normalTextColor;
        }

        // Update optional speaker name label
        if (speakerNameText != null)
        {
            bool hasName = !string.IsNullOrEmpty(speakerName);
            speakerNameText.gameObject.SetActive(hasName);
            if (hasName) speakerNameText.text = speakerName;
        }

        StopAllCoroutines();
        StartCoroutine(TypeLine(lines[0]));
    }

    // Immediately closes dialogue when the player gets hit mid-conversation
    public void ForceClose()
    {
        StopAllCoroutines();
        if (panel != null) panel.SetActive(false);
        typing = false;
        isThoughtActive = false;
        IsTalking = false;
    }

    void Update()
    {
        if (!IsTalking || PauseMenu.IsGamePaused) return;
        if (Time.frameCount == startFrame) return; // prevents the button press that started dialogue from immediately skipping

        bool advancePressed = Input.GetKeyDown(KeyCode.UpArrow)
            || Input.GetKeyDown(KeyCode.Z)
            || Input.GetKeyDown(KeyCode.E)
            || (isThoughtActive && Input.GetKeyDown(KeyCode.A));

        if (!advancePressed) return;

        if (typing)
        {
            StopAllCoroutines();
            textBox.maxVisibleCharacters = currentPageEndChar + 1;
            typing = false;
        }
        else if (textBox.pageToDisplay < textBox.textInfo.pageCount)
        {
            textBox.pageToDisplay++;
            StartCoroutine(TypeCurrentPage());
        }
        else if (index < lines.Length - 1)
        {
            index++;
            StartCoroutine(TypeLine(lines[index]));
        }
        else
        {
            StartCoroutine(Close());
        }
    }

    IEnumerator TypeLine(string line)
    {
        textBox.text = line;
        textBox.pageToDisplay = 1;
        textBox.maxVisibleCharacters = 0;

        // Wait a frame for UI layout to update, then briefly show all text so TMP calculates page breaks right
        yield return null;
        textBox.maxVisibleCharacters = int.MaxValue;
        textBox.ForceMeshUpdate();
        textBox.maxVisibleCharacters = 0;

        yield return StartCoroutine(TypeCurrentPage());
    }

    IEnumerator TypeCurrentPage()
    {
        typing = true;

        // pageToDisplay starts at 1, pageInfo array starts at 0
        TMP_PageInfo pageInfo = textBox.textInfo.pageInfo[textBox.pageToDisplay - 1];
        int firstChar = pageInfo.firstCharacterIndex;
        currentPageEndChar = pageInfo.lastCharacterIndex;

        for (int i = firstChar; i <= currentPageEndChar; i++)
        {
            textBox.maxVisibleCharacters = i + 1;

            // Play voice blip every other letter so it doesn't sound like static
            char c = textBox.textInfo.characterInfo[i].character;
            if (char.IsLetterOrDigit(c) && i % 2 == 0 && !currentVoice.IsNull)
            {
                RuntimeManager.PlayOneShot(currentVoice);
            }

            yield return new WaitForSeconds(letterDelay);
        }

        typing = false;
    }

    IEnumerator Close()
    {
        panel.SetActive(false);
        isThoughtActive = false;
        yield return null; // wait 1 frame before unlocking input so UpArrow/A doesn't re-trigger immediately
        IsTalking = false;
    }
}
