using UnityEngine;

public class HieroglyphCurveFeedback : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private HieroglyphCurveTracker tracker;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private MeshRenderer targetMeshRenderer;

    [Header("Punta luminosa / Partículas (Opcional)")]
    [SerializeField] private Transform tipVfxTransform;
    [SerializeField] private ParticleSystem dragParticles;

    [Header("Audio (Opcional)")]
    [SerializeField] private AudioSource loopAudioSource;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.25f);
    [SerializeField] private AudioSource oneShotSource;
    [SerializeField] private AudioClip completeClip;

    private Material instanceMaterial;
    private Vector3 startWorldPos;

    private static readonly int StartPosID = Shader.PropertyToID("_StartPosition");
    private static readonly int TipPosID = Shader.PropertyToID("_TipPosition");
    private static readonly int ProgressID = Shader.PropertyToID("_Progress");
    private static readonly int CompletedID = Shader.PropertyToID("_IsCompleted");

    private void Awake()
    {
        if (tracker == null) tracker = GetComponent<HieroglyphCurveTracker>();
        if (targetMeshRenderer == null) targetMeshRenderer = GetComponent<MeshRenderer>();

        startWorldPos = (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
            ? waypoints[0].position
            : transform.position;

        if (targetMeshRenderer != null)
        {
            instanceMaterial = targetMeshRenderer.material;
            instanceMaterial.SetVector(StartPosID, startWorldPos);
            instanceMaterial.SetVector(TipPosID, startWorldPos);
            instanceMaterial.SetFloat(ProgressID, 0f);
            instanceMaterial.SetFloat(CompletedID, 0f);
        }

        if (tipVfxTransform != null)
            tipVfxTransform.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (tracker == null) return;
        tracker.OnProgressUpdated += HandleProgressUpdated;
        tracker.OnDraggingStateChanged += HandleDraggingChanged;
        tracker.OnCompleted += HandleCompleted;
    }

    private void OnDisable()
    {
        if (tracker == null) return;
        tracker.OnProgressUpdated -= HandleProgressUpdated;
        tracker.OnDraggingStateChanged -= HandleDraggingChanged;
        tracker.OnCompleted -= HandleCompleted;
    }

    private void HandleProgressUpdated(float progress, Vector3 tipWorldPos)
    {
        if (instanceMaterial != null)
        {
            instanceMaterial.SetVector(StartPosID, startWorldPos);
            instanceMaterial.SetVector(TipPosID, tipWorldPos);
            instanceMaterial.SetFloat(ProgressID, progress);
        }

        if (tipVfxTransform != null)
            tipVfxTransform.position = tipWorldPos;

        if (loopAudioSource != null && loopAudioSource.isPlaying)
            loopAudioSource.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, progress);
    }

    private void HandleDraggingChanged(bool isDragging)
    {
        if (tipVfxTransform != null)
            tipVfxTransform.gameObject.SetActive(isDragging);

        if (dragParticles != null)
        {
            if (isDragging) dragParticles.Play();
            else dragParticles.Stop();
        }

        if (loopAudioSource != null)
        {
            if (isDragging && !loopAudioSource.isPlaying) loopAudioSource.Play();
            else if (!isDragging && loopAudioSource.isPlaying) loopAudioSource.Stop();
        }
    }

    private void HandleCompleted()
    {
        if (instanceMaterial != null)
        {
            instanceMaterial.SetFloat(ProgressID, 1f);
            instanceMaterial.SetFloat(CompletedID, 1f);
        }

        if (oneShotSource != null && completeClip != null)
            oneShotSource.PlayOneShot(completeClip);
    }
}