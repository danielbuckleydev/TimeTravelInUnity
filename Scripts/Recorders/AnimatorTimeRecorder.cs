using UnityEngine;

public struct AnimatorTimeRecord
{
    public int StateHash;
    public float StateTime;

    public int TransitionToStateHash;
    public DurationUnit TransitionDurationUnit;
    public float TransitionDuration;
    public float TransitionTime;
}


/// <summary>
/// Records the Animator state over time. Make sure to attach the AnimatorTimeRecorderSMB behaviour to the Animator Behavior.
/// </summary>
[RequireComponent(typeof(Animator))]
public class AnimatorTimeRecorder : TimeRecorder<AnimatorTimeRecord>
{
    protected override bool automaticallyRecord => false;

    private Animator anim;

    void Awake ()
    {
        anim = GetComponent<Animator>();
    }

    protected override void Start ()
    {
        base.Start();

        AnimatorTimeRecorderSMB smb = anim.GetBehaviour<AnimatorTimeRecorderSMB>();

        if(!smb)
        {
            Debug.LogError("Animation Controller must have the 'AnimatorTimeRecorderSMB' behavior attached!", anim);
            return;
        }

        smb.OnAnimatorStateEnter += OnEnterState;
        smb.OnAnimatorStateExit += OnExitState;
    }

    void OnEnterState ()
    {
        if(TimeController.Instance.IsInPast)
            return;

        CreateNewRecord();
    }

    void OnExitState ()
    {
        if(TimeController.Instance.IsInPast)
            return;

        CreateNewRecord();
    }

    protected override AnimatorTimeRecord GenerateRecord ()
    {
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo nextStateInfo = anim.GetNextAnimatorStateInfo(0);
        AnimatorTransitionInfo transitionInfo = anim.GetAnimatorTransitionInfo(0);

        AnimatorTimeRecord record = new AnimatorTimeRecord();

        record.StateHash = stateInfo.shortNameHash;
        record.StateTime = stateInfo.normalizedTime;

        if(anim.IsInTransition(0))
        {
            record.TransitionToStateHash = nextStateInfo.shortNameHash;
            record.TransitionDurationUnit = transitionInfo.durationUnit;
            record.TransitionDuration = transitionInfo.duration;
            record.TransitionTime = transitionInfo.normalizedTime;
        }
        else
        {
            record.TransitionTime = -1.0f;
        }

        return record;
    }

    protected override AnimatorTimeRecord GetInterpolatedRecord (AnimatorTimeRecord a, AnimatorTimeRecord b, float t)
    {
        AnimatorTimeRecord record = a;

        if(a.StateHash != b.StateHash)
        {
            record.StateTime = a.StateTime + (recordRate * t);
        }
        else
        {
            record.StateTime = Mathf.Lerp(a.StateTime, b.StateTime, t);
        }

        return record;
    }

    protected override void PlaybackRecord (AnimatorTimeRecord record)
    {
        anim.Play(record.StateHash, 0, record.StateTime);

        if(record.TransitionTime > 0)
        {
            if(record.TransitionDurationUnit == DurationUnit.Fixed)
            {
                anim.CrossFadeInFixedTime(record.TransitionToStateHash, record.TransitionDuration, 0, 0, record.TransitionTime);
            }
            else
            {
                anim.CrossFade(record.TransitionToStateHash, record.TransitionDuration, 0, 0, record.TransitionTime);
            }
        }
    }

    /*
    protected override bool CanCompressRecord (AnimatorTimeRecord record, AnimatorTimeRecord prev, AnimatorTimeRecord next)
    {
        return false;
    }
    */
}