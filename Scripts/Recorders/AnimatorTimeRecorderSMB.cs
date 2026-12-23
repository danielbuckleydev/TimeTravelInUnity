using UnityEngine;

/// <summary>
/// Add this behaviour to all animator controllers you wish to be recorded.
/// </summary>
public class AnimatorTimeRecorderSMB : StateMachineBehaviour
{
    public event System.Action OnAnimatorStateEnter;
    public event System.Action OnAnimatorStateExit;

    public override void OnStateEnter (Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        OnAnimatorStateEnter?.Invoke();
    }

    public override void OnStateExit (Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        OnAnimatorStateExit?.Invoke();
    }
}