using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandsManager : MonoBehaviour
{
    public static HandsManager Instance;

    [Header("Arms")]
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;

    [Header("Timing")]
    [SerializeField] private float timer = 0.5f;
    public float PoseDuration => timer;

    public bool LockPose { get; set; }

    private readonly Dictionary<Transform, Quaternion> originalRotations = new();
    private readonly Dictionary<Transform, Coroutine> running = new();

    private void Awake()
    {
        Instance = this;

        CacheOriginal(leftArm);
        CacheOriginal(rightArm);
    }

    private void CacheOriginal(Transform arm)
    {
        if (arm == null) return;
        if (!originalRotations.ContainsKey(arm))
            originalRotations.Add(arm, arm.localRotation);
    }

    public void ResetOriginal(ArmTarget target)
    {
        foreach (var arm in GetArms(target))
        {
            if (arm == null) continue;
            originalRotations[arm] = arm.localRotation;
        }
    }

    public void SetPose(HandPose pose, ArmTarget target = ArmTarget.Both)
    {
        if (LockPose) return;

        switch (pose)
        {
            case HandPose.Puzzle:
                RotateToX(target, 90f, timer);
                break;

            case HandPose.Gameplay:
                Restore(target, timer);
                break;
        }
    }

    public void RotateToX(ArmTarget target, float targetX, float duration)
    {
        if (LockPose) return;

        foreach (var arm in GetArms(target))
            StartArmRoutine(arm, CoRotateArmToX(arm, targetX, duration));
    }

    public void Restore(ArmTarget target, float duration)
    {
        if (LockPose) return;

        foreach (var arm in GetArms(target))
        {
            if (arm == null) continue;

            CacheOriginal(arm);

            Quaternion original = originalRotations[arm];
            StartArmRoutine(arm, CoRotateToRotation(arm, original, duration));
        }
    }

    private IEnumerable<Transform> GetArms(ArmTarget target)
    {
        switch (target)
        {
            case ArmTarget.Left:
                return new[] { leftArm };

            case ArmTarget.Right:
                return new[] { rightArm };

            default:
                return new[] { leftArm, rightArm };
        }
    }

    private void StartArmRoutine(Transform arm, IEnumerator routine)
    {
        if (arm == null) return;

        if (running.TryGetValue(arm, out var c) && c != null)
            StopCoroutine(c);

        running[arm] = StartCoroutine(routine);
    }

    private IEnumerator CoRotateArmToX(Transform arm, float targetX, float duration)
    {
        if (arm == null) yield break;

        Quaternion startRotation = arm.localRotation;
        Vector3 currentEuler = arm.localEulerAngles;
        Quaternion targetRotation = Quaternion.Euler(targetX, currentEuler.y, currentEuler.z);

        float time = 0f;
        while (time < duration)
        {
            arm.localRotation = Quaternion.Slerp(startRotation, targetRotation, Mathf.SmoothStep(0f, 1f, time / duration));
            time += Time.deltaTime;
            yield return null;
        }

        arm.localRotation = targetRotation;
    }

    private IEnumerator CoRotateToRotation(Transform arm, Quaternion targetRotation, float duration)
    {
        if (arm == null) yield break;

        Quaternion startRotation = arm.localRotation;

        float time = 0f;
        while (time < duration)
        {
            arm.localRotation = Quaternion.Slerp(startRotation, targetRotation, Mathf.SmoothStep(0f, 1f, time / duration));
            time += Time.deltaTime;
            yield return null;
        }

        arm.localRotation = targetRotation;
    }
}

public enum HandPose
{
    None,
    Puzzle,
    Gameplay
}

public enum ArmTarget
{
    Left,
    Right,
    Both
}
