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
}