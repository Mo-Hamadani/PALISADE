using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text text;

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
            text.text = line;
            yield return new WaitForSeconds(secondsPerLine);
        }
        panel.SetActive(false);
        routine = null;
    }

}