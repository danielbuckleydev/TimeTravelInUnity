using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyTimeRecorder : TransformTimeRecorder
{
    /// <summary>
    /// Rigidbodies are constantly colliding with other objects and bouncing around, so we want to capture that snappy detail in our recording.
    /// Every physics frame (in the FixedUpdate function), we check to see how much the velocity has changed.
    /// If it exceeds this amount, then we create a new record. This is likely due to the Rigidbody hitting a wall or bouncing off something.
    /// </summary>
    [SerializeField] private float velocityChangeNewRecordThreshold = 2.0f;

    /// <summary>
    /// When we collide with another object, should we create a record? This can help with snappy playback.
    /// This is very similar to velocityChangeNewRecordThreshold, and you may find one better than the other depending on your use case.
    /// </summary>
    [SerializeField] private bool createRecordOnCollide = true;

    // We want to keep track of our most recent velocities when entering playback, so when we return to recording, that state can be resumed.
    private Vector3 cachedLinearVelocity;
    private Vector3 cachedAngularVelocity;

    private Vector3 lastFrameLinearVelocity;

    private Rigidbody rig;

    void Awake ()
    {
        rig = GetComponent<Rigidbody>();
    }

    protected override void Start()
    {
        base.Start();
        lastFrameLinearVelocity = rig.linearVelocity;
    }




    /*
    protected override TransformTimeRecord GenerateRecord()
    {
        return new TransformTimeRecord
        {
            Position = rig.position,
            Rotation = rig.rotation
        };
    }
    */





    void FixedUpdate ()
    {
        // Don't do anything if not recording.
        if(currentTimeState != TimeState.Recording)
            return;
        
        // Don't create a new record if we're not moving.
        if(velocityChangeNewRecordThreshold <= 0.0f)
            return;
        
        float velocityChange = Vector3.Distance(lastFrameLinearVelocity, rig.linearVelocity);

        if(velocityChange > velocityChangeNewRecordThreshold && currentTime > 0.0f)
        {
            ForceCreateNewRecord();
        }

        lastFrameLinearVelocity = rig.linearVelocity;
    }

    protected override void EnterPlayback ()
    {
        base.EnterPlayback();

        cachedLinearVelocity = rig.linearVelocity;
        cachedAngularVelocity = rig.angularVelocity;

        rig.isKinematic = true;
    }

    protected override void ExitPlayback ()
    {
        base.ExitPlayback();

        rig.isKinematic = false;

        rig.linearVelocity = cachedLinearVelocity;
        rig.angularVelocity = cachedAngularVelocity;
    }

    void OnCollisionEnter (Collision collision)
    {
        if(!createRecordOnCollide)
            return;

        // Don't create a record when in playback.
        if(TimeController.Instance.IsInPast)
            return;

        // Don't create a record if we have already done so this frame.
        if(timeSinceLastRecord == 0.0f)
            return;
        
        ForceCreateNewRecord();
    }
}
