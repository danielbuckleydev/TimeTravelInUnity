using UnityEngine;
using System.Collections.Generic;
using System.Globalization;

[RequireComponent(typeof(AudioSource))]
public class AudioSourceTimeRecorder : RecorderBase
{
    private class AudioSourceTimeRecord
    {
        public float StartTime;
        public float StopTime = -1;
        public AudioClip Clip;
        public float Volume;
        public float Pitch;

        public AudioSource PlaybackAudioSource;
    }

    private List<AudioSourceTimeRecord> records = new List<AudioSourceTimeRecord>();
    private List<int> currentlyPlayingRecords = new List<int>();

    private float currentTime => TimeController.Instance.CurrentTime;

    // Components
    private AudioSource source;

    #region Subscribe to Events

    void OnEnable ()
    {
        TimeController.Instance.OnChangedTimeState += OnChangedTimeState;
        TimeController.Instance.OnSetCurrentTime += OnSetCurrentTime;
        TimeController.Instance.OnSetTimeScale += OnSetTimeScale;
    }

    void OnDisable ()
    {
        TimeController.Instance.OnChangedTimeState -= OnChangedTimeState;
        TimeController.Instance.OnSetCurrentTime -= OnSetCurrentTime;
        TimeController.Instance.OnSetTimeScale -= OnSetTimeScale;
    }

    #endregion

    void Awake ()
    {
        source = GetComponent<AudioSource>();
    }

    void CreateNewRecord (AudioClip clip)
    {
        AudioSourceTimeRecord record = new AudioSourceTimeRecord();

        record.StartTime = currentTime;
        record.Clip = clip;
        record.Volume = source.volume;
        record.Pitch = source.pitch;

        records.Add(record);
    }

    /// <summary>
    /// Returns true if the given record should be playing at the requested time.
    /// </summary>
    bool ShouldPlay (float time, AudioSourceTimeRecord record)
    {
        // No if before record played, or if after it has finished.
        if(time < record.StartTime || time > record.StartTime + record.Clip.length)
            return false;

        // No if we are after the stop time.
        if(record.StopTime > 0 && time > record.StopTime)
            return false;

        return true;
    }

    /// <summary>
    /// Called when a playback audio source needs to stop being played.
    /// </summary>
    void DisposePlaybackAudioSource (int recordIndex)
    {
        currentlyPlayingRecords.Remove(recordIndex);
        TimeController.Instance.AudioSourcePool.Dispose(records[recordIndex].PlaybackAudioSource);
        records[recordIndex].PlaybackAudioSource = null;
    }

    void Update ()
    {
        for(int i = 0; i < records.Count; i++)
        {
            // Figure out if the sound should be playing at this current time.
            AudioSourceTimeRecord record = records[i];
            bool shouldPlay = ShouldPlay(currentTime, record);

            // Is the sound currently playing?
            if(currentlyPlayingRecords.Contains(i))
            {
                // Should it not be playing? Stop the playback audio source if so.
                if(!shouldPlay)
                    DisposePlaybackAudioSource(i);

                continue;
            }

            // If the sound shouldn't be playing, skip over it.
            if(!shouldPlay)
                continue;

            // Don't start sound playback if we're in the present.
            if(!TimeController.Instance.IsInPast)
                continue;

            // Otherwise, we need to begin playing the sound.
            record.PlaybackAudioSource = TimeController.Instance.AudioSourcePool.Get();
            record.PlaybackAudioSource.transform.parent = transform;
            record.PlaybackAudioSource.transform.localPosition = Vector3.zero;

            // We want the playback audio source to match all the settings of our one.
            record.PlaybackAudioSource.minDistance = source.minDistance;
            record.PlaybackAudioSource.maxDistance = source.maxDistance;
            record.PlaybackAudioSource.spatialBlend = source.spatialBlend;
            record.PlaybackAudioSource.spread = source.spread;
            record.PlaybackAudioSource.rolloffMode = source.rolloffMode;
            record.PlaybackAudioSource.reverbZoneMix = source.reverbZoneMix;
            record.PlaybackAudioSource.bypassReverbZones = source.bypassReverbZones;
            record.PlaybackAudioSource.bypassEffects = source.bypassEffects;
            record.PlaybackAudioSource.bypassListenerEffects = source.bypassListenerEffects;
            record.PlaybackAudioSource.panStereo = source.panStereo;
            record.PlaybackAudioSource.outputAudioMixerGroup = source.outputAudioMixerGroup;

            record.PlaybackAudioSource.volume = record.Volume;
            record.PlaybackAudioSource.pitch = record.Pitch * TimeController.Instance.TimeScale;
            record.PlaybackAudioSource.clip = record.Clip;
            record.PlaybackAudioSource.Play();
            record.PlaybackAudioSource.time = currentTime - record.StartTime;

            currentlyPlayingRecords.Add(i);
        }
    }

    #region Event Listeners

    void OnSetCurrentTime (float time)
    {
        // Loop through each playback audio source that's currently playing...
        for(int i = 0; i < currentlyPlayingRecords.Count; i++)
        {
            // Figure out if the sound should be playing at this current time.
            AudioSourceTimeRecord record = records[currentlyPlayingRecords[i]];

            // If it shouldn't be playing right now, don't worry just skip, we'll dispose of it in Update.
            if(!ShouldPlay(time, record))
                continue;

            // Update the audio source to be playing the sound at the correct time.
            record.PlaybackAudioSource.time = Mathf.Clamp(time - record.StartTime, 0, record.Clip.length);
        }
    }

    // Called when TimeController.TimeScale is changed.
    void OnSetTimeScale (float timeScale)
    {
        // Loop through each playback audio source that's currently playing...
        for(int i = 0; i < currentlyPlayingRecords.Count; i++)
        {
            // Adjust the pitch to match the time scale.
            AudioSourceTimeRecord record = records[currentlyPlayingRecords[i]];
            record.PlaybackAudioSource.pitch = record.Pitch * timeScale;
        }
    }

    // Called when TimeController.CurrentTimeState is changed.
    void OnChangedTimeState (TimeState timeState)
    {
        // Stop playing our main audio source when we enter playback.
        if(timeState == TimeState.Playback)
        {
            source.Stop();
        }    
    }

    #endregion

    #region Wrapper Functions

    public void Play ()
    {
        if(TimeController.Instance.IsInPast)
            return;

        source.Play();
        CreateNewRecord(source.clip);
    }

    public void Stop ()
    {
        if(TimeController.Instance.IsInPast)
            return;

        source.Stop();

        // If we have no records, don't try and set its stop time.
        if(records.Count == 0)
            return;

        // The record we want to access is the most recently created one.
        AudioSourceTimeRecord record = records[records.Count - 1];

        // If we have already stopped this record, don't do it again.
        if(record.StopTime > 0)
            return;

        // Set the record's stop time.
        record.StopTime = currentTime;
    }

    public void PlayOneShot (AudioClip clip)
    {
        if(TimeController.Instance.IsInPast)
            return;

        source.PlayOneShot(clip);
        CreateNewRecord(clip);
    }

    #endregion

    public override TimeRecorderDebugInfo GetDebugInfo()
    {
        return new TimeRecorderDebugInfo
        {
            NumRecords = records.Count
        };
    }
}
