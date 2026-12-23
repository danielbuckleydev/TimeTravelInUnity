using UnityEngine;
using UnityEngine.InputSystem;

public enum TimeState
{
    Recording,
    Playback
}

public enum TimeDirection
{
    Forward,
    Paused,
    Backward
}

[DefaultExecutionOrder(-10)]
public class TimeController : SingletonMonoBehaviour<TimeController>
{
    [SerializeField] private bool useGlobalRPS = false;
    public bool UseGlobalRPS => useGlobalRPS;

    [SerializeField] private int globalRPS = 15;
    public float GlobalRecordRate => 1.0f / globalRPS;

    public float CurrentTime { get; private set; }
    public float MostRecentTime { get; private set; }
    public float TimeScale { get; private set; } = 1.0f;

    public TimeState CurrentTimeState { get; private set; }
    public TimeDirection CurrentTimeDirection { get; private set; }

    public float DeltaTime => TimeScale * Time.deltaTime;
    public bool IsInPast => CurrentTime < MostRecentTime;

    private float timeLastFrame;

    // Component Pools
    public ComponentPool<AudioSource> AudioSourcePool { get; private set; } = new ComponentPool<AudioSource>();

    // Events
    public event System.Action OnStopTime;
    public event System.Action<float> OnSetCurrentTime;
    public event System.Action<float> OnSetTimeScale;
    public event System.Action<TimeState> OnChangedTimeState;
    public event System.Action<TimeDirection> OnChangedTimeDirection;

    void Update ()
    {
        if(TimeScale >= 0.0f)
        {
            Time.timeScale = TimeScale;
            CurrentTime += Time.deltaTime;
        }
        else
        {
            Time.timeScale = 1.0f;
            CurrentTime += TimeScale * Time.deltaTime;
        }

        // Prevent current time from going negative.
        CurrentTime = Mathf.Clamp(CurrentTime, 0.0f, float.PositiveInfinity);

        // Update time state.
        if(CurrentTime <= MostRecentTime && CurrentTimeState != TimeState.Playback)
        {
            CurrentTimeState = TimeState.Playback;
            OnChangedTimeState?.Invoke(CurrentTimeState);
        }
        else if(CurrentTime > MostRecentTime && CurrentTimeState != TimeState.Recording)
        {
            CurrentTimeState = TimeState.Recording;
            OnChangedTimeState?.Invoke(CurrentTimeState);
        }

        // Update time direction.
        if(CurrentTime > timeLastFrame && CurrentTimeDirection != TimeDirection.Forward)
        {
            CurrentTimeDirection = TimeDirection.Forward;
            OnChangedTimeDirection?.Invoke(CurrentTimeDirection);
        }
        else if(CurrentTime < timeLastFrame && CurrentTimeDirection != TimeDirection.Backward)
        {
            CurrentTimeDirection = TimeDirection.Backward;
            OnChangedTimeDirection?.Invoke(CurrentTimeDirection);
        }
        else if(CurrentTime == timeLastFrame && CurrentTimeDirection != TimeDirection.Paused)
        {
            CurrentTimeDirection = TimeDirection.Paused;
            OnChangedTimeDirection?.Invoke(CurrentTimeDirection);
        }

        // Update most recent time.
        if(CurrentTime > MostRecentTime)
            MostRecentTime = CurrentTime;

        if(CurrentTime == 0.0f)
            SetTimeScale(0.0f);

        timeLastFrame = CurrentTime;
    }

    public void StopTime ()
    {
        CurrentTimeState = TimeState.Playback;
        OnStopTime?.Invoke();
        SetTimeScale(0.0f);
        CurrentTime -= 0.001f;
    }

    public void ResumeTime ()
    {
        SetTimeScale(1.0f);
    }

    public void SetCurrentTime (float newTime)
    {
        if(newTime > MostRecentTime)
            return;

        CurrentTimeState = TimeState.Playback;
        CurrentTime = newTime;
        OnSetCurrentTime?.Invoke(newTime);
    }

    public void SetTimeScale (float newTimeScale)
    {
        TimeScale = newTimeScale;
        OnSetTimeScale?.Invoke(newTimeScale);
    }
}
