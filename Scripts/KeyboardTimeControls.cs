using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardTimeControls : MonoBehaviour
{
    [SerializeField] private InputAction pauseTimeInput;
    [SerializeField] private InputAction reversePlaybackInput;
    [SerializeField] private InputAction forwardPlaybackInput;

    private TimeController tc => TimeController.Instance;

    void Start ()
    {
        pauseTimeInput.Enable();
        reversePlaybackInput.Enable();
        forwardPlaybackInput.Enable();
    }

    void Update ()
    {
        if(pauseTimeInput.WasPressedThisFrame())
            tc.SetTimeScale(tc.TimeScale == 0.0f ? 1.0f : 0.0f);

        if(reversePlaybackInput.WasPressedThisFrame())
            tc.SetTimeScale(-1.0f);

        if(forwardPlaybackInput.WasPressedThisFrame())
            tc.SetTimeScale(1.0f);

        float scrollInput = Mouse.current.scroll.value.y;

        if(scrollInput != 0.0f)
            tc.SetTimeScale(tc.TimeScale + (scrollInput * 0.05f));
    }
}
