using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    private float shakeMagnitude = 0.3f;
    private CinemachineCameraOffset cameraOffset;
    private float shakeTime;
    private Vector3 originalOffset;
    private bool initialized = false;

    private void Awake()
    {
        TryInit();
    }

    private void OnEnable()
    {
        NewEventManager.OnDoorOpen += OnTriggerShake;
    }

    private void OnDisable()
    {
        NewEventManager.OnDoorOpen -= OnTriggerShake;
    }

    private void TryInit()
    {
        if (!initialized)
        {
            cameraOffset = GetComponent<CinemachineCameraOffset>();
            if (cameraOffset != null)
            {
                originalOffset = cameraOffset.Offset;
                initialized = true;
            }
        }
    }

    private void OnTriggerShake()
    {
        TriggerShake(1f, 0.02f);
    }

    public void TriggerShake(float duration, float magnitude)
    {
        TryInit();
        if (!initialized) return;

        shakeMagnitude = magnitude;
        shakeTime = duration;
    }

    private void Update()
    {
        if (!initialized) return;

        if (shakeTime > 0)
        {
            cameraOffset.Offset = originalOffset + Random.insideUnitSphere * shakeMagnitude;
            shakeTime -= Time.deltaTime;
        }
        else
        {
            cameraOffset.Offset = originalOffset;
        }
    }
}