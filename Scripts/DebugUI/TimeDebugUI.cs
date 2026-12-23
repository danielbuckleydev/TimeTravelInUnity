using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class TimeDebugUI : MonoBehaviour
{
    [SerializeField] private float updateRate = 0.1f;
    private float lastUpdateTime;

    // Components
    [SerializeField] private TMP_Text timeStateText;
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text recordersText;
    [SerializeField] private Image timelineFill;

    // Timeline Colours
    [SerializeField] private Color recordingColor = Color.white;
    [SerializeField] private Color playbackColor = Color.white;

    private HashSet<RecorderBase> recorders = new HashSet<RecorderBase>();

    void Start ()
    {
        recorders = FindObjectsByType<RecorderBase>().ToHashSet();
    }

    void Update ()
    {
        if(Time.unscaledTime - lastUpdateTime < updateRate)
            return;

        UpdateUI();
    }

    void UpdateUI ()
    {
        lastUpdateTime = Time.unscaledTime;
        TimeController controller = TimeController.Instance;

        if(controller == null)
            return;

        timeStateText.text = controller.CurrentTimeState == TimeState.Playback ? "[PLAYBACK]" : "[RECORDING]";

        infoText.text = $"Current Time: {controller.CurrentTime.ToString("F2")}s\n" +
                        $"Most Recent: {controller.MostRecentTime.ToString("F2")}\n" +
                        $"Time Scale: {controller.TimeScale.ToString("F2")}";

        timelineFill.fillAmount = Mathf.Clamp01(controller.CurrentTime / controller.MostRecentTime);
        timelineFill.color = controller.CurrentTimeState == TimeState.Playback ? playbackColor : recordingColor;

        // Recorders
        int totalRecords = 0;
        int compressedRecords = 0;

        foreach(RecorderBase recorder in recorders)
        {
            TimeRecorderDebugInfo info = recorder.GetDebugInfo();

            totalRecords += info.NumRecords;
            compressedRecords += info.RecordsCompressed;
        }

        int compressPercent = Mathf.RoundToInt(((float)compressedRecords / (float)(totalRecords + compressedRecords)) * 100.0f);

        recordersText.text = $"Recorders: {recorders.Count}\n" +
                             $"- Records: {totalRecords}\n" +
                             $"- Compressed: {compressedRecords} ({compressPercent}%)";
    }
}
