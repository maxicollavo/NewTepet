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

    private static readonly int StartPosID = Shader.PropertyToID("_StartPosition");
    private static readonly int TipPosID = Shader.PropertyToID("_TipPosition");
    private static readonly int CompletedID = Shader.PropertyToID("_IsCompleted");

    private void Awake()
    {
        if (tracker == null) tracker = GetComponent<HieroglyphCurveTracker>();
        if (targetMeshRenderer == null) targetMeshRenderer = GetComponent<MeshRenderer>();

        if (targetMeshRenderer != null)
        {
            // Crea una instancia del material solo para esta pieza (no afecta a las demás)
            instanceMaterial = targetMeshRenderer.material;

            if (waypoints != null && waypoints.Length > 0)
            {
                Vector3 startPos = waypoints[0].position;
                instanceMaterial.SetVector(StartPosID, startPos);
                instanceMaterial.SetVector(TipPosID, startPos);
            }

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
            instanceMaterial.SetVector(TipPosID, tipWorldPos);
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
            instanceMaterial.SetFloat(CompletedID, 1f);
        }

        if (oneShotSource != null && completeClip != null)
            oneShotSource.PlayOneShot(completeClip);
    }
}