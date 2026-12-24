using System.Collections;
using UnityEngine;
using TMPro;
using FMODUnity;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public static bool IsTalking;

    public GameObject panel;
    public TMP_Text textBox;
    public EventReference blipSound;
    public float letterDelay = 0.04f;

    EventReference currentVoice;
    string[] lines;
    int index;
    bool typing;
    int startFrame;

    // Tracks the last character index of the current page so skipping typing doesn't jump ahead.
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
        Say(blipSound, newLines);
    }

    public void Say(EventReference voice, string[] newLines)
    {
        currentVoice = voice;
        lines = newLines;
        index = 0;
        IsTalking = true;
        panel.SetActive(true);
        startFrame = Time.frameCount;

        StopAllCoroutines();
        StartCoroutine(TypeLine(lines[0]));
    }

    void Update()
    {
        if (!IsTalking) return;
        if (Time.frameCount == startFrame) return;
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (typing)
        {
            // Reveal the rest of the CURRENT page immediately.
            StopAllCoroutines();
            textBox.maxVisibleCharacters = currentPageEndChar + 1;
            typing = false;
        }
        else if (textBox.pageToDisplay < textBox.textInfo.pageCount)
        {
            // More pages left in this same line: flip to the next page and type it.
            textBox.pageToDisplay++;
            StartCoroutine(TypeCurrentPage());
        }
        else if (index < lines.Length - 1)
        {
            // No more pages in this line: move to the next line in the array.
            index++;
            StartCoroutine(TypeLine(lines[index]));
        }
        else
        {
            // All pages and lines finished: close the box.
            StartCoroutine(Close());
        }
    }

    IEnumerator TypeLine(string line)
    {
        textBox.text = line;
        textBox.pageToDisplay = 1;
        textBox.maxVisibleCharacters = 0;

        // Wait 1 frame so Unity's Canvas calculates the stretched RectTransform size!
        yield return null;

        // Now let TMP measure page breaks at the true panel size
        textBox.maxVisibleCharacters = int.MaxValue;
        textBox.ForceMeshUpdate();

        // Hide characters again before typing starts
        textBox.maxVisibleCharacters = 0;

        yield return StartCoroutine(TypeCurrentPage());
    }

    IEnumerator TypeCurrentPage()
    {
        typing = true;

        // Get the exact character range for the active page (pageToDisplay starts at 1, array starts at 0).
        TMP_PageInfo pageInfo = textBox.textInfo.pageInfo[textBox.pageToDisplay - 1];
        int firstChar = pageInfo.firstCharacterIndex;
        currentPageEndChar = pageInfo.lastCharacterIndex;

        for (int i = firstChar; i <= currentPageEndChar; i++)
        {
            textBox.maxVisibleCharacters = i + 1;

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
        yield return null;
        IsTalking = false;
    }
}
