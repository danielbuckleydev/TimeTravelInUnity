using UnityEngine;

public abstract class RecorderBase : MonoBehaviour
{
    public abstract TimeRecorderDebugInfo GetDebugInfo();
}

public struct TimeRecorderDebugInfo
{
    public int NumRecords;
    public int RecordsCompressed;
}

