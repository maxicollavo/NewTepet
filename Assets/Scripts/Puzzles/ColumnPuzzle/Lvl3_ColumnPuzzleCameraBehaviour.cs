using Unity.Cinemachine;
using UnityEngine;

public class Lvl3_ColumnPuzzleCameraBehaviour : MonoBehaviour
{
    [Header("Cinemachine")]
    private CinemachineCamera puzzleCam;
    [SerializeField] private Transform secondaryTarget;

    [Header("Settings")]
    [SerializeField] private KeyCode holdKey = KeyCode.R;
    [SerializeField] private float lookUpSpeed = 2f;
    [SerializeField] private float returnSpeed = 2.5f;
    [SerializeField] private float verticalLift = 0f;

    public bool CanLook { get; set; }

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private float progress;
    private bool hasInitialized;

    private void Awake()
    {
        if (puzzleCam == null)
        {
            puzzleCam = GetComponent<CinemachineCamera>();
        }

        if (!hasInitialized && puzzleCam != null)
        {
            originalPosition = puzzleCam.transform.position;
            originalRotation = puzzleCam.transform.rotation;
            hasInitialized = true;
        }
    }

    private void Update()
    {
        if (puzzleCam == null || secondaryTarget == null) return;

        bool isHolding = CanLook && Input.GetKey(holdKey);

        if (isHolding)
        {
            progress = Mathf.MoveTowards(progress, 1f, lookUpSpeed * Time.deltaTime);
        }
        else if (progress > 0f)
        {
            progress = Mathf.MoveTowards(progress, 0f, returnSpeed * Time.deltaTime);
        }

        ApplyCameraTransform();
    }

    private void ApplyCameraTransform()
    {
        float smoothT = Mathf.SmoothStep(0f, 1f, progress);

        Vector3 targetPosition = originalPosition + Vector3.up * verticalLift;
        Vector3 currentPosition = Vector3.Lerp(originalPosition, targetPosition, smoothT);

        Vector3 direction = secondaryTarget.position - currentPosition;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        puzzleCam.transform.position = currentPosition;
        puzzleCam.transform.rotation = Quaternion.Slerp(originalRotation, targetRotation, smoothT);
    }

    public void ResetLookAt()
    {
        progress = 0f;

        if (hasInitialized && puzzleCam != null)
        {
            puzzleCam.transform.position = originalPosition;
            puzzleCam.transform.rotation = originalRotation;
        }
    }
}