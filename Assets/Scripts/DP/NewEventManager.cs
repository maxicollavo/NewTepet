using System;
using UnityEngine;

public class NewEventManager : MonoBehaviour
{
    public static event Action<bool> OnPaused;
    public static event Action OnFreezePlayer;
    public static event Action OnUnfreezePlayer;

    public static event Action CameraOnCinematic;
    public static event Action CameraOnGameplay;
    public static event Action CameraOnPuzzle;

    public static event Action OnDoorOpen;

    public static event Action<Vector3, Quaternion> OnChangeRoom;

    public static event Action OnPickeable;

    #region Ring Level
    public static event Action OnEnableElevatorButton;
    public static event Action OnElevatorButtonPressed;
    public static event Action LvlFour_OnPuzzleSolved;
    #endregion

    public static void TriggerCinematic() => CameraOnCinematic?.Invoke();
    public static void TriggerGameplay() => CameraOnGameplay?.Invoke();
    public static void TriggerPuzzle() => CameraOnPuzzle?.Invoke();
    public static void TriggerDoorOpen() => OnDoorOpen?.Invoke();
    public static void TriggerPause(bool state) => OnPaused?.Invoke(state);
    public static void TriggerChangeRoom(Vector3 position, Quaternion rotation) => OnChangeRoom?.Invoke(position, rotation);
    public static void TriggerEnableElevatorButton() => OnEnableElevatorButton?.Invoke();
    public static void TriggerElevatorButtonPressed() => OnElevatorButtonPressed?.Invoke();
    public static void TriggerPickeable() => OnPickeable?.Invoke();
    public static void TriggerLevelFourPuzzleSolved() => LvlFour_OnPuzzleSolved?.Invoke();

    public static void TriggerFreeze(bool state)
    {
        if (state)
            OnFreezePlayer?.Invoke();
        else
            OnUnfreezePlayer?.Invoke();
    }
}