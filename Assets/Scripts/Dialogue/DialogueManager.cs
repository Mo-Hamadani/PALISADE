using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float charactersPerSecond = 40f;

    private Coroutine routine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        panel.SetActive(false);
    }

    public void Play(string[] lines, float secondsPerLine)
    {
        if (lines == null || lines.Length == 0) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(PlayLines(lines, secondsPerLine));
    }
    private IEnumerator PlayLines(string[]lines, float secondsPerLine)
    {
        panel.SetActive(true);
        foreach (string line in lines)
        {
            yield return TypeLine(line);
            yield return new WaitForSeconds(secondsPerLine);
        }
        panel.SetActive(false);
        routine = null;
    }

    private IEnumerator TypeLine(string line)
    {
        text.text = line;
        text.maxVisibleCharacters = 0;
        text.ForceMeshUpdate();

        int total = text.textInfo.characterCount;
        float delay = 1f / charactersPerSecond;

        for (int i = 1; i <= total; i++)
        {
            text.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }
    }

}