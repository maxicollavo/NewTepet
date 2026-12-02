using System;
using UnityEngine;

public class NewEventManager : MonoBehaviour
{
    public static event Action<bool> OnPaused;
    public static event Action OnFreezePlayer;
    public static event Action OnUnfreezePlayer;

    public static event Action<Vector3, Quaternion> OnChangeRoom;

    #region Ring Level
    public static event Action ActivateElevatorButton;
    #endregion


    public static void TriggerPause(bool state)
    {
        OnPaused?.Invoke(state);
    }

    public static void TriggerFreeze(bool state)
    {
        if (state)
            OnFreezePlayer?.Invoke();
        else
            OnUnfreezePlayer?.Invoke();
    }

    public static void TriggerChangeRoom(Vector3 position, Quaternion rotation)
    {
        OnChangeRoom?.Invoke(position, rotation);
    }

    public static void ActivateLaserButton()
    {
        ActivateElevatorButton?.Invoke();
    }
}