using UnityEngine;

[System.Serializable]
public class AmbientLayer
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 0.5f;
}

public class AmbientZone : MonoBehaviour
{
    public AmbientLayer[] layers;
    public float fadeTime = 2f;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (AmbientManager.Instance == null) return;
        AmbientManager.Instance.EnterZone(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (AmbientManager.Instance == null) return;
        AmbientManager.Instance.ExitZone(this);
    }
}
