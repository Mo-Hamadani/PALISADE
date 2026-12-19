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
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HideAll();
    }

    public void Play(DialogueLine[] lines, float secondsPerLine)
    {
        if (lines == null || lines.Length == 0) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(PlayLines(lines, secondsPerLine));
    }
    private IEnumerator PlayLines(DialogueLine[] lines, float secondsPerLine)
    {
        foreach (DialogueLine line in lines)
        {
            SpeakerUI ui = GetUI(line.speaker);

            HideAll();
            ui.panel.SetActive(true);

            yield return TypeLine(ui.text, line.text);
            yield return new WaitForSeconds(secondsPerLine);
        }

        HideAll();
        routine = null;
    }

    private IEnumerator TypeLine(TMP_Text target, string line)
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

    private void HideAll()
    {
        playerUI.panel.SetActive(false);
        otherUI.panel.SetActive(false);
    }
}