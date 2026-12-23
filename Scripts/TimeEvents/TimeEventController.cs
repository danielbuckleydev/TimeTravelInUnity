using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

[DefaultExecutionOrder(-1)]
public class TimeEventController : SingletonMonoBehaviour<TimeEventController>
{
    private List<TimeEvent> events = new List<TimeEvent>();

    public int NumEvents => events.Count;
    private float currentTime => TimeController.Instance.CurrentTime;

    private float lastFrameTime;

    void Update ()
    {
        if(events.Count == 0 || !TimeController.Instance.IsInPast)
            return;

        // Are we moving forward through time?
        if(currentTime > lastFrameTime)
        {
            for(int i = 0; i < events.Count; i++)
            {
                if(events[i].Last == TimeEvent.LastTrigger.Post) continue;
                if(events[i].TriggerTime > currentTime) continue;

                events[i].PostTrigger();
            }
        }
        // Are we moving back through time?
        else if(currentTime < lastFrameTime)
        {
            for(int i = events.Count - 1; i >= 0; i--)
            {
                if(events[i].Last == TimeEvent.LastTrigger.Pre) continue;
                if(events[i].TriggerTime < currentTime) continue;

                events[i].PreTrigger();
            }
        }

        lastFrameTime = currentTime;
    }

    public void CreateNewEvent (System.Action onPreTrigger, System.Action onPostTrigger, bool invokeNow = true)
    {
        TimeEvent timeEvent = new TimeEvent(currentTime);
        timeEvent.OnPreTrigger += onPreTrigger;
        timeEvent.OnPostTrigger += onPostTrigger;

        events.Add(timeEvent);

        if(invokeNow)
            onPostTrigger?.Invoke();
    }
}