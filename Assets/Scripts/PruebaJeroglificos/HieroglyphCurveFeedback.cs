using UnityEngine;

[RequireComponent(typeof(HieroglyphCurveTracker))]
public class HieroglyphCurveFeedback : MonoBehaviour
{
    [Header("Visual con LineRenderer (Opcional)")]
    [SerializeField] private LineRenderer fillLine;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private int subdivisionsPerSegment = 6; // Suaviza las curvas

    [Header("Punta luminosa / Partículas")]
    [SerializeField] private Transform tipVfxTransform; // Luz puntual o partículas en la punta
    [SerializeField] private ParticleSystem sparkParticles;

    [Header("Audio")]
    [SerializeField] private AudioSource loopAudioSource; // Sonido continuo de piedra/energía
    [SerializeField] private AudioSource oneShotSource;
    [SerializeField] private AudioClip completeClip;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.25f);

    private HieroglyphCurveTracker tracker;
    private Vector3[] smoothPoints;

    private void Awake()
    {
        tracker = GetComponent<HieroglyphCurveTracker>();
        BuildSmoothCurve();

        if (fillLine != null)
        {
            fillLine.positionCount = 0;
        }
        if (tipVfxTransform != null)
        {
            tipVfxTransform.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        tracker.OnProgressUpdated += HandleProgressUpdated;
        tracker.OnDraggingStateChanged += HandleDraggingChanged;
        tracker.OnCompleted += HandleCompleted;
    }

    private void OnDisable()
    {
        tracker.OnProgressUpdated -= HandleProgressUpdated;
        tracker.OnDraggingStateChanged -= HandleDraggingChanged;
        tracker.OnCompleted -= HandleCompleted;
    }

    // Genera puntos intermedios suaves (Catmull-Rom) para que el LineRenderer no se vea poligonal
    private void BuildSmoothCurve()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        int totalSegments = waypoints.Length - 1;
        int totalPoints = totalSegments * subdivisionsPerSegment + 1;
        smoothPoints = new Vector3[totalPoints];

        int idx = 0;
        for (int i = 0; i < totalSegments; i++)
        {
            Vector3 p0 = waypoints[Mathf.Max(i - 1, 0)].position;
            Vector3 p1 = waypoints[i].position;
            Vector3 p2 = waypoints[i + 1].position;
            Vector3 p3 = waypoints[Mathf.Min(i + 2, waypoints.Length - 1)].position;

            for (int step = 0; step < subdivisionsPerSegment; step++)
            {
                float t = step / (float)subdivisionsPerSegment;
                smoothPoints[idx++] = CatmullRom(p0, p1, p2, p3, t);
            }
        }
        smoothPoints[idx] = waypoints[waypoints.Length - 1].position;
    }

    private void HandleProgressUpdated(float progress, Vector3 tipWorldPos)
    {
        if (tipVfxTransform != null)
        {
            tipVfxTransform.position = tipWorldPos;
        }

        if (loopAudioSource != null && loopAudioSource.isPlaying)
        {
            loopAudioSource.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, progress);
        }

        if (fillLine != null && smoothPoints != null && smoothPoints.Length > 1)
        {
            // Si se reinició a 0, borramos la línea por completo y salimos
            if (progress <= 0.001f)
            {
                fillLine.positionCount = 0;
                return;
            }

            float exactIndex = progress * (smoothPoints.Length - 1);
            int fullCount = Mathf.FloorToInt(exactIndex);
            float remainder = exactIndex - fullCount;

            int renderCount = Mathf.Clamp(fullCount + 2, 2, smoothPoints.Length);
            fillLine.positionCount = renderCount;

            for (int i = 0; i <= fullCount && i < renderCount; i++)
            {
                fillLine.SetPosition(i, smoothPoints[i]);
            }

            if (fullCount + 1 < renderCount)
            {
                Vector3 lastInterp = Vector3.Lerp(smoothPoints[fullCount], smoothPoints[fullCount + 1], remainder);
                fillLine.SetPosition(fullCount + 1, lastInterp);
            }
        }
    }

    private void HandleDraggingChanged(bool isDragging)
    {
        if (tipVfxTransform != null && !tracker.IsCompleted)
            tipVfxTransform.gameObject.SetActive(isDragging);

        if (sparkParticles != null)
        {
            if (isDragging) sparkParticles.Play();
            else sparkParticles.Stop();
        }

        if (loopAudioSource != null)
        {
            if (isDragging && !loopAudioSource.isPlaying) loopAudioSource.Play();
            else if (!isDragging && loopAudioSource.isPlaying) loopAudioSource.Stop();
        }
    }

    private void HandleCompleted()
    {
        if (tipVfxTransform != null) tipVfxTransform.gameObject.SetActive(false);
        if (sparkParticles != null) sparkParticles.Stop();
        if (loopAudioSource != null) loopAudioSource.Stop();

        if (oneShotSource != null && completeClip != null)
        {
            oneShotSource.PlayOneShot(completeClip);
        }
    }

    private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }
}