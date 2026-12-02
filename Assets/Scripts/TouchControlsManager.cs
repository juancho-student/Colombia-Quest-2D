
using UnityEngine;
using UnityEngine.InputSystem;

public class TouchControlsManager : MonoBehaviour
{
    [Header("Touch Controls")]
    public GameObject touchControlsCanvas;

    private void Start()
    {
        bool hasTouchScreen =
            Input.touchSupported ||
            Touchscreen.current != null;

        if (touchControlsCanvas != null)
        {
            touchControlsCanvas.SetActive(hasTouchScreen);

            Debug.Log(
                "Touch support detected: " + hasTouchScreen
            );
        }
        else
        {
            Debug.LogWarning(
                "TouchControlsCanvas reference is missing."
            );
        }
    }
}
