using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [System.Serializable]
    public class SpeakerUI
    {
        public GameObject panel;
        public TMP_Text text;
    }

    [SerializeField] private SpeakerUI playerUI;
    [SerializeField] private SpeakerUI otherUI;
    [SerializeField] private float charactersPerSecond = 40f;

    private Coroutine routine;

    private void Awake()
    {
        //only need one dialogue manager in scene
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HideAll(); // hides all dialogue boxes
    }

    public void Play(DialogueLine[] lines, float secondsPerLine)
    {
        if (lines == null || lines.Length == 0) return;
        if (routine != null) StopCoroutine(routine); //if you enter a new conversation, stop the current one and start the new
        routine = StartCoroutine(PlayLines(lines, secondsPerLine));
    }

    //goes through each line so it shows the right speakers dialogue panel
    private IEnumerator PlayLines(DialogueLine[] lines, float secondsPerLine)
    {
        foreach (DialogueLine line in lines)
        {
            SpeakerUI ui = GetUI(line.speaker); //pick which speaker you want

            HideAll();
            ui.panel.SetActive(true);

            //types line then waits before starting the next one
            yield return TypeLine(ui.text, line.text);
            yield return new WaitForSeconds(secondsPerLine);
        }

        HideAll();
        routine = null;
    }

    private IEnumerator TypeLine(TMP_Text target, string line) //one character at a time
    {
        target.text = line;
        target.maxVisibleCharacters = 0;
        target.ForceMeshUpdate();

        int total = target.textInfo.characterCount;
        float delay = 1f / charactersPerSecond;

        for (int i = 1; i <= total; i++)
        {
            target.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }
    }

    private SpeakerUI GetUI(Speaker speaker)
    {
        return speaker == Speaker.Player ? playerUI : otherUI;
    }

    private void HideAll()//hides both dialogue boxes
    {
        playerUI.panel.SetActive(false);
        otherUI.panel.SetActive(false);
    }
}