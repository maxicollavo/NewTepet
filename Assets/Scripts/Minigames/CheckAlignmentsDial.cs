using System;
using UnityEngine;

public class CheckAlignmentsDial : MonoBehaviour
{
    public RotatableDial[] dials;

    [Tooltip("GameObject vacío cuya dirección forward se usará como objetivo")]
    public Transform alignmentTarget;

    [Tooltip("Si está activado, usa alignmentTarget.forward; si no, apunta desde el dial hacia alignmentTarget")]
    public bool matchTargetForward = true;

    [Tooltip("Tolerancia en grados")]
    public float tolerance = 5f;

    private GameObject[] dialsGos;
    public Action OnDialAligned;

    private void Start()
    {
        dialsGos = new GameObject[dials.Length];

        if (DialManager.Instance != null)
        {
            DialManager.Instance.OnSpaceAction += CheckAlignments;
        }

        for (int i = 0; i < dials.Length; i++)
        {
            if (dials[i] != null && dials[i].transform.childCount > 0)
            {
                dialsGos[i] = dials[i].transform.GetChild(0).gameObject;
            }
        }
    }

    private void OnDestroy()
    {
        if (DialManager.Instance != null)
        {
            DialManager.Instance.OnSpaceAction -= CheckAlignments;
        }
    }

    public RotatableDial[] GetDials() => dials;

    private Vector3 GetTargetDirection(Transform dialTransform)
    {
        if (alignmentTarget == null)
            return Vector3.down;

        if (matchTargetForward)
            return alignmentTarget.forward.normalized;

        return (alignmentTarget.position - dialTransform.position).normalized;
    }

    private void CheckAlignments()
    {
        if (dials == null || dials.Length == 0) return;

        bool allAligned = true;

        for (int i = 0; i < dials.Length; i++)
        {
            if (dials[i] == null) continue;

            Vector3 currentDir = dials[i].transform.forward.normalized;
            Vector3 targetDir = GetTargetDirection(dials[i].transform);
            float angleDiff = Vector3.Angle(currentDir, targetDir);

            Debug.Log($"Dial {i} ({dials[i].name}) -> diff: {angleDiff:F2}°");

            if (angleDiff > tolerance)
            {
                allAligned = false;
            }
        }

        if (allAligned)
        {
            DialsAligned();
        }
    }

    private void DialsAligned()
    {
        OnDialAligned?.Invoke();
    }

    private void OnDrawGizmos()
    {
        if (dials == null) return;

        for (int i = 0; i < dials.Length; i++)
        {
            if (dials[i] == null) continue;

            Vector3 origin = dials[i].transform.position;
            Vector3 currentDir = dials[i].transform.forward.normalized;
            Vector3 targetDir = GetTargetDirection(dials[i].transform);
            float angleDiff = Vector3.Angle(currentDir, targetDir);

            Gizmos.color = angleDiff <= tolerance ? Color.green : Color.red;
            Gizmos.DrawRay(origin, currentDir * 1.5f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(origin, targetDir * 1.5f);
        }
    }
}
