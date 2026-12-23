using UnityEngine;
using System.Collections.Generic;

public abstract class TimeRecorder<TRecord> : RecorderBase
{
    [SerializeField] private int recordsPerSecond = 10;
    protected float recordRate;

    private List<float> bufferTimes = new List<float>();
    private List<TRecord> bufferRecords = new List<TRecord>();
    private float lastRecordCreateTime = -100.0f;

    protected TimeState currentTimeState = TimeState.Recording;

    protected virtual bool automaticallyRecord { get; } = true;

    protected float currentTime => TimeController.Instance.CurrentTime;
    protected float timeSinceLastRecord => TimeController.Instance.CurrentTime - lastRecordCreateTime;

    // Compression
    [SerializeField] private bool canCompress = true;
    private int recordCompressInterval = 30;
    private int lastCompressIndex;
    private int totalRecordsCompressed;

    // Abstract Functions
    protected abstract TRecord GenerateRecord ();
    protected abstract TRecord GetInterpolatedRecord (TRecord a, TRecord b, float t);
    protected abstract void PlaybackRecord (TRecord record);

    protected virtual void Start ()
    {
        recordRate = 1.0f / recordsPerSecond;
        CreateNewRecord();
    }

    void OnEnable()
    {
        TimeController.Instance.OnStopTime += OnStopTime;
    }

    void OnDisable()
    {
        TimeController.Instance.OnStopTime -= OnStopTime;
    }

    void Update ()
    {
        // If paused or in the past, enter playback.
        if(TimeController.Instance.IsInPast && currentTimeState != TimeState.Playback)
        {
            currentTimeState = TimeState.Playback;
            EnterPlayback();
        }
        // If in the present/future, exit playback.
        else if(!TimeController.Instance.IsInPast && currentTimeState != TimeState.Recording)
        {
            currentTimeState = TimeState.Recording;
            ExitPlayback();
        }

        // If recording and its time to create a record, do so!
        if(currentTimeState == TimeState.Recording && CanCreateRecord())// timeSinceLastRecord >= recordRate)
        {
            CreateNewRecord();
        }
        // If we are in the past, play previous records.
        else if(currentTimeState == TimeState.Playback)
        {
            int a = 0;

            for(int i = 0; i < bufferRecords.Count; i++)
            {
                if(bufferTimes[i] <= currentTime)
                    a = i;
                else
                    break;
            }

            int b = bufferRecords.Count - 1 == a ? a : a + 1;
            float t = Mathf.InverseLerp(bufferTimes[a], bufferTimes[b], currentTime);

            TRecord record = GetInterpolatedRecord(bufferRecords[a], bufferRecords[b], t);

            PlaybackRecord(record);

        }
    }

    // ADD AT THE END when we implement GLOBAL record rate!!!

    bool CanCreateRecord ()
    {
        if(!automaticallyRecord)
            return false;

        TimeController controller = TimeController.Instance;

        if(controller.UseGlobalRPS && timeSinceLastRecord >= controller.GlobalRecordRate)
            return true;

        if(timeSinceLastRecord >= recordRate)
            return true;

        return false;
    }

    protected void CreateNewRecord ()
    {
        // Don't create a duplicate record.
        if(currentTime == lastRecordCreateTime)
            return;

        // Don't create a record in the past.
        if(currentTime < lastRecordCreateTime)
            return;

        lastRecordCreateTime = currentTime;

        bufferTimes.Add(lastRecordCreateTime);
        bufferRecords.Add(GenerateRecord());

        TryCompressRecords();
    }

    public void ForceCreateNewRecord ()
    {
        CreateNewRecord();
    }

    protected virtual void EnterPlayback ()
    {

    }

    protected virtual void ExitPlayback ()
    {

    }


    protected virtual void OnStopTime ()
    {
        // Make sure we don't create a record in the past.
        if(currentTime < lastRecordCreateTime)
            return;

        ForceCreateNewRecord();
    }


    // COMPRESSION

    protected virtual bool CanCompressRecord (TRecord record, TRecord prev, TRecord next)
    {
        return false;
    }

    void TryCompressRecords ()
    {
        if(!canCompress)
            return;

        // Haven't generated enough records to exceed the compress interval yet.
        if(bufferRecords.Count - lastCompressIndex < recordCompressInterval)
            return;

        List<TRecord> recordsToRemove = new List<TRecord>();
        List<float> timesToRemove = new List<float>();

        // Loop from the last record we compressed to the most recent.
        for(int i = lastCompressIndex; i < bufferRecords.Count; i++)
        {
            // Continue if first record.
            if(i == 0)
                continue;

            // Continue if last record.
            if(i == bufferRecords.Count - 1)
                continue;

            TRecord prev = bufferRecords[i - 1];
            TRecord next = bufferRecords[i + 1];

            // If the record can be compressed (removed from the buffer), add it to the list.
            if(CanCompressRecord(bufferRecords[i], prev, next))
            {
                recordsToRemove.Add(bufferRecords[i]);
                timesToRemove.Add(bufferTimes[i]);
            }
        }

        // Delete all the records designated to be removed.
        for(int i = 0; i < recordsToRemove.Count; i++)
        {
            bufferRecords.Remove(recordsToRemove[i]);
            bufferTimes.Remove(timesToRemove[i]);
        }

        lastCompressIndex = bufferRecords.Count - 1;
        totalRecordsCompressed += recordsToRemove.Count;
    }







    public override TimeRecorderDebugInfo GetDebugInfo ()
    {
        return new TimeRecorderDebugInfo
        {
            NumRecords = bufferRecords.Count,
            RecordsCompressed = totalRecordsCompressed
        };
    }
}
