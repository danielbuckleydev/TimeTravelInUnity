using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class AudioSourceTimeSync : MonoBehaviour, ISpawnTime
{
    private const float DESYNC_ADJUST_THRESHOLD = 0.1f;

    private float startTime = -1.0f;
    private AudioSource source;

    private float currentTime => TimeController.Instance.CurrentTime;

    void Awake ()
    {
        source = GetComponent<AudioSource>();
    }

    void Start ()
    {
        if(startTime < 0.0f)
            startTime = currentTime;
    }

    public void SetSpawnTime (float time)
    {
        startTime = time;
    }

    void Update ()
    {
        // Sync pitch with time scale (slow motion and reverse time).
        source.pitch = TimeController.Instance.TimeScale;

        // Calculate the time difference as there may be a desync.
        // If there was a desync, sync the audio time with the CurrentTime.
        if(Mathf.Abs((currentTime - startTime) - source.time) > DESYNC_ADJUST_THRESHOLD)
        {
            float targetTime = Mathf.Max(0.0f, currentTime - startTime);

            if(targetTime < source.clip.length || source.loop)
            {
                source.time = targetTime;
                source.Play();
            }
            else
            {
                source.Stop();
            }
        }
    }
}


