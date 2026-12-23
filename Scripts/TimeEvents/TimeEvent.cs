
public class TimeEvent
{
    public enum LastTrigger
    {
        Pre,
        Post
    }

    public float TriggerTime;

    // When moving back in time, if the event is triggered, this gets invoked.
    public event System.Action OnPreTrigger;

    // When moving forwards in time, if the event is triggered, this gets invoked.
    public event System.Action OnPostTrigger;

    public LastTrigger Last = LastTrigger.Post;

    public TimeEvent (float triggerTime)
    {
        TriggerTime = triggerTime;
    }

    public void PreTrigger ()
    {
        OnPreTrigger?.Invoke();
        Last = LastTrigger.Pre;
    }

    public void PostTrigger ()
    {
        OnPostTrigger?.Invoke();
        Last = LastTrigger.Post;
    }
}


