using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    private void OnEnable()
    {
        NewEventManager.CameraOnCinematic += CursorDisabled;
        NewEventManager.CameraOnGameplay += CursorDisabled;
        NewEventManager.CameraOnPuzzle += CursorEnabled;
    }

    private void OnDisable()
    {
        NewEventManager.CameraOnCinematic -= CursorDisabled;
        NewEventManager.CameraOnGameplay -= CursorDisabled;
        NewEventManager.CameraOnPuzzle -= CursorEnabled;
    }

    private void CursorEnabled()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CursorDisabled()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}