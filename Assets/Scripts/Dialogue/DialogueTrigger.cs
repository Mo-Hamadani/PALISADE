using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DialogureTrigger : MonoBehaviour
{
    [TextArea(2, 4)]
    [SerializeField] private string[] lines;
    [SerializeField] private float secondsPerLine = 3f;
    [SerializeField] private bool playOnce = true;

    private bool played;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (playOnce && played) return;

        played = true;
        DialogueManager.Instance.Play(lines, secondsPerLine);
    }
}