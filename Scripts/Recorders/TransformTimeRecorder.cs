using UnityEngine;

public struct TransformTimeRecord
{
    public Vector3 Position;
    public Quaternion Rotation;
}

public class TransformTimeRecorder : TimeRecorder<TransformTimeRecord>
{
    [SerializeField] private float compressionVelocityThreshold = 0.01f;
    [SerializeField] private float compressionRotationThreshold = 0.01f;

    protected override TransformTimeRecord GenerateRecord ()
    {
        return new TransformTimeRecord
        {
            Position = transform.position,
            Rotation = transform.rotation
        };
    }

    protected override TransformTimeRecord GetInterpolatedRecord (TransformTimeRecord a, TransformTimeRecord b, float t)
    {
        return new TransformTimeRecord
        {
            Position = Vector3.Lerp(a.Position, b.Position, t),
            Rotation = Quaternion.Lerp(a.Rotation, b.Rotation, t)
        };
    }

    protected override void PlaybackRecord (TransformTimeRecord record)
    {
        transform.position = record.Position;
        transform.rotation = record.Rotation;
    }

    protected override bool CanCompressRecord (TransformTimeRecord record, TransformTimeRecord prev, TransformTimeRecord next)
    {
        // For compressing our Transform records, we check 2 things.

        // 1. We first check the difference in velocity. If the records are all travelling in the same direction and at the same speed, we can
        // remove the middle one as no data will be lost if it's missing.
        // We get the difference between the two velocities and compare to a given threshold which can be configured in the Inspector.

        // 2. We then check how far we have rotated from the previous to next records. If we have rotated less than the given
        // threshold, then we can compress as no rotation data will be missing.

        // We compress the record if one or both of the above conditions have been met.

        Vector3 aVelocity = record.Position - prev.Position;
        Vector3 bVelocity = next.Position - record.Position;

        float velocityDifference = (bVelocity - aVelocity).magnitude;

        if(velocityDifference > compressionVelocityThreshold)
            return false;

        if(Quaternion.Angle(prev.Rotation, next.Rotation) > compressionRotationThreshold)
            return false;

        return true;
    }
}
