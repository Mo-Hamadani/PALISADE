using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AmbientManager : MonoBehaviour
{
    public static AmbientManager Instance { get; private set; }
    [Tooltip("Plays when the player isn't inside any zone.")]
    [SerializeField] private AmbientZone defaultZone;
    [SerializeField] private UnityEngine.Audio.AudioMixerGroup mixerGroup;

    //audiosources playing one rooms layers

    private class Bank
    {
        public readonly List<AudioSource> sources = new List<AudioSource>();
        public float[] targets = new float[0];
    }
    private Bank active, inactive;
    private readonly List<AmbientZone> zoneStack = new List<AmbientZone>();
    private AmbientZone currentZone;
    private Coroutine fadeRoutine;
    private bool fading;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        active = new Bank();
        inactive = new Bank();
    }

    private void Start()
    {
        // Start the game playing the default zone's sound.
        if (defaultZone != null) SwitchTo(defaultZone);
    }

    private AudioSource CreateSource(string objName)
    {
        var go = new GameObject(objName);
        go.transform.SetParent(transform);
        var src = go.AddComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 0f; //2D
        src.volume = 0f;
        src.outputAudioMixerGroup = mixerGroup;
        return src;
    }
    private void EnsureSources(Bank bank, int count)
    {
        while (bank.sources.Count < count)
            bank.sources.Add(CreateSource("Ambient" + bank.sources.Count));
    }
    public void EnterZone(AmbientZone zone)// Called by AmbientZone when the player walks into a zone.
    {

        if (zone == null) return;
        zoneStack.Remove(zone);
        zoneStack.Add(zone);
        SwitchTo(zone);
    }
    public void ExitZone(AmbientZone zone)
    // Called by AmbientZone when the player leaves a zone.
    // Goes back to the previous zone, or the default if there isn't one.
    {
        zoneStack.Remove(zone);
        var next = zoneStack.Count > 0 ? zoneStack[zoneStack.Count - 1] : defaultZone;
        SwitchTo(next);
    }
    private void SwitchTo(AmbientZone zone)
    {
        if (zone == null || zone == currentZone) return;

        CompleteFade(); //if we're mid-fade, snap it to done first
        currentZone = zone;

        int n = zone.layers.Length;
        EnsureSources(inactive, n);
        inactive.targets = new float[n];

        for (int i = 0; i < inactive.sources.Count; i++)
        {
            var src = inactive.sources[i];
            if (i < n)
            {
                src.clip = zone.layers[i].clip;
                src.volume = 0f;
                src.Play();
                inactive.targets[i] = zone.layers[i].volume;
            }
            else
            {
                src.Stop();
            }
        }
        fadeRoutine = StartCoroutine(Crossfade(zone.fadeTime));
    }
    private IEnumerator Crossfade(float duration)
    {
        fading = true;

        var outStart = new float[active.sources.Count];
        for (int i = 0; i < outStart.Length; i++)
            outStart[i] = active.sources[i].volume;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);

            for (int i = 0; i < active.sources.Count; i++)
                active.sources[i].volume = Mathf.Lerp(outStart[i], 0f, k);

            for (int i = 0; i < inactive.targets.Length; i++)
                inactive.sources[i].volume = Mathf.Lerp(0f, inactive.targets[i], k);

            yield return null;
        }
        CompleteFade();
    }
    private void CompleteFade()
    {
        if (!fading) return;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);

        foreach (var s in active.sources) { s.volume = 0f; s.Stop(); }
        for (int i = 0; i < inactive.targets.Length; i++)
            inactive.sources[i].volume = inactive.targets[i];

        var tmp = active; active = inactive; inactive = tmp;
        fading = false;
    }
}
