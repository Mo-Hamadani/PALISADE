using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class EnemyGrowl : MonoBehaviour
{
    [SerializeField] private AudioClip[] growls; //if there's more than one audio clip then it picks a random one
    [Range(0f, 1f)][SerializeField] private float volume = 0.8f;
    [SerializeField] private float minDelay = 5f;
    [SerializeField] private float maxDelay = 10f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);

    private AudioSource source; // plays sound
    private int lastIndex = -1; // remembers what was last played and doesn't repeat it twice in a row
    private float nextGrowlTime;

    private void Awake()
    {
        Debug.Log("Script alive");
        source = GetComponent<AudioSource>();
        source.playOnAwake = false; // don't play anything on game start
        source.loop = false; // don't play on repeat
        source.spatialBlend = 1f;
        source.minDistance = 3f; //full volume at this distance
        source.maxDistance = 25f; //no audio past this point
        source.rolloffMode = AudioRolloffMode.Linear;
    }

    private void OnEnable()
    {
        ScheduleNextGrowl();
    }

    private void Update()
    {
        // Time.time is the number of seconds since the game started
        if (Time.time >= nextGrowlTime)
        {
            PlayGrowl();
            ScheduleNextGrowl();   // always set the next one, even if PlayGrowl fails
        }
    }

        private void ScheduleNextGrowl()
    {
        nextGrowlTime = Time.time + Random.Range(minDelay, maxDelay);
    }

    private void PlayGrowl()
    {
        Debug.Log("Growl!");
        if (growls == null || growls.Length == 0) return; //don't do anything if there's no audio clips attatched

        int i = Random.Range(0, growls.Length); //picks random clip
        if (growls.Length > 1 && i == lastIndex) i = (i + 1) % growls.Length;//if it's same as last play the next one if there's multiple clips

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);
        source.PlayOneShot(growls[i], volume);
    }
}