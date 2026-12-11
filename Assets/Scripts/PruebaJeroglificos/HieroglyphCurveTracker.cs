using System;
using UnityEngine;

public class HieroglyphCurveTracker : MonoBehaviour
{
    [Header("Ruta de la curva (en orden: 0 = inicio)")]
    [SerializeField] private Transform[] waypoints;

    [Header("Ajustes de detección")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private bool useScreenCenter = false;
    [SerializeField] private float maxInteractDistance = 5f;
    [SerializeField] private float lateralTolerance = 0.08f;
    [SerializeField] private float startPointRadius = 0.08f; // Radio alrededor del primer waypoint para poder empezar
    [SerializeField] private LayerMask interactLayer = ~0;

    [Header("Penalización al salirse o soltar")]
    [SerializeField] private bool resetOnExit = true;
    [SerializeField] private bool decayOnRelease = false;
    [SerializeField] private float decaySpeed = 0.8f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    public event Action<float, Vector3> OnProgressUpdated;
    public event Action<bool> OnDraggingStateChanged;
    public event Action OnCompleted;

    public float Progress => currentProgress;
    public bool IsCompleted => isCompleted;

    private int currentSegment = 0;
    [SerializeField] private float currentProgress = 0f;
    private bool isCompleted = false;
    private bool isDragging = false;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void Update()
    {
        if (isCompleted || waypoints == null || waypoints.Length < 2) return;

        // 1. Al hacer clic izquierdo, SOLO permite enganchar si tocás el primer punto (waypoints[0])
        if (Input.GetMouseButtonDown(0))
        {
            if (TryGetStartHit(out Vector3 startPos))
            {
                currentSegment = 0;
                currentProgress = 0f;
                SetDragging(true);
                OnProgressUpdated?.Invoke(0f, startPos);

                if (showDebugLogs)
                    Debug.Log($"[Jeroglífico] Iniciado correctamente en {waypoints[0].name}");
            }
            else if (showDebugLogs)
            {
                Debug.LogWarning($"[Jeroglífico] Tenés que empezar desde {waypoints[0].name} (el principio).");
            }
        }

        // 2. Mientras mantiene apretado y está enganchado
        if (isDragging && Input.GetMouseButton(0))
        {
            if (TryGetValidHit(out RaycastHit hit, out Vector3 closestPoint, out int hitSegment, out float t, out float dist))
            {
                currentSegment = hitSegment;
                float candidateProgress = (currentSegment + t) / (waypoints.Length - 1);

                if (candidateProgress > currentProgress)
                {
                    currentProgress = candidateProgress;
                    OnProgressUpdated?.Invoke(currentProgress, closestPoint);

                    if (showDebugLogs)
                        Debug.Log($"[Jeroglífico] Progreso: {(currentProgress * 100f):F1}% | Tramo {currentSegment} | dist={dist:F3}");

                    if (currentSegment >= waypoints.Length - 2 && t >= 0.96f)
                    {
                        Complete();
                        return;
                    }
                }
            }
            else
            {
                if (showDebugLogs) Debug.LogWarning("[Jeroglífico] CORTE: Te saliste de la línea -> Reiniciando.");
                SetDragging(false);
                if (resetOnExit) ResetProgress();
            }
        }
        else if (isDragging && !Input.GetMouseButton(0))
        {
            if (showDebugLogs) Debug.Log("[Jeroglífico] Soltaste el clic antes de terminar -> Reiniciando.");
            SetDragging(false);
            if (resetOnExit) ResetProgress();
        }

        // 3. Retroceso opcional al soltar (si resetOnExit está desactivado)
        if (!isDragging && !resetOnExit && decayOnRelease && currentProgress > 0f)
        {
            currentProgress = Mathf.MoveTowards(currentProgress, 0f, decaySpeed * Time.deltaTime);
            currentSegment = Mathf.Clamp(Mathf.FloorToInt(currentProgress * (waypoints.Length - 1)), 0, waypoints.Length - 2);
            OnProgressUpdated?.Invoke(currentProgress, GetWorldPositionAtProgress(currentProgress));
        }
    }

    private bool TryGetStartHit(out Vector3 startPos)
    {
        startPos = waypoints[0].position;

        if (!TryRaycastSelf(out Vector3 hitPoint))
            return false;

        // Solo arranca si el clic cae dentro de startPointRadius alrededor de waypoints[0]
        float distToStart = Vector3.Distance(hitPoint, waypoints[0].position);
        return distToStart <= startPointRadius;
    }

    private bool TryGetValidHit(out RaycastHit dummyHit, out Vector3 closestPointOnSegment, out int bestSegment, out float bestT, out float bestDist)
    {
        dummyHit = default;
        closestPointOnSegment = Vector3.zero;
        bestSegment = currentSegment;
        bestT = 0f;
        bestDist = float.MaxValue;

        if (!TryRaycastSelf(out Vector3 hitPoint))
            return false;

        // Permite retroceder 1 tramo por micro-ajustes del mouse y avanzar hasta 3 tramos en curvas con puntos cercanos
        int minSegmentToCheck = Mathf.Max(0, currentSegment - 1);
        int maxSegmentToCheck = Mathf.Min(currentSegment + 3, waypoints.Length - 2);

        for (int seg = minSegmentToCheck; seg <= maxSegmentToCheck; seg++)
        {
            Vector3 a = waypoints[seg].position;
            Vector3 b = waypoints[seg + 1].position;
            Vector3 ab = b - a;
            float sqrLen = ab.sqrMagnitude;
            if (sqrLen < 0.00001f) continue;

            float segT = Mathf.Clamp01(Vector3.Dot(hitPoint - a, ab) / sqrLen);
            Vector3 pointOnSeg = a + ab * segT;
            float d = Vector3.Distance(hitPoint, pointOnSeg);

            if (d < bestDist)
            {
                bestDist = d;
                bestSegment = seg;
                bestT = segT;
                closestPointOnSegment = pointOnSeg;
            }
        }

        return bestDist <= lateralTolerance;
    }

    private bool TryRaycastSelf(out Vector3 hitPoint)
    {
        hitPoint = Vector3.zero;

        Vector3 screenPoint = useScreenCenter
            ? new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f)
            : Input.mousePosition;

        Ray ray = playerCamera.ScreenPointToRay(screenPoint);
        Debug.DrawRay(ray.origin, ray.direction * maxInteractDistance, isDragging ? Color.green : Color.red);

        // 1. Intenta golpear directamente el collider de este jeroglífico (ignorando otros colliders en el medio)
        RaycastHit[] hits = Physics.RaycastAll(ray, maxInteractDistance, interactLayer);
        float closestSelfDist = float.MaxValue;
        bool foundSelf = false;

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTr = hits[i].collider.transform;
            if (hitTr == transform || hitTr.IsChildOf(transform))
            {
                if (hits[i].distance < closestSelfDist)
                {
                    closestSelfDist = hits[i].distance;
                    hitPoint = hits[i].point;
                    foundSelf = true;
                }
            }
        }

        if (foundSelf) return true;

        // 2. Fallback: plano mirando hacia la cámara en la profundidad exacta de waypoints[0]
        Plane curvePlane = new Plane(-playerCamera.transform.forward, waypoints[0].position);
        if (curvePlane.Raycast(ray, out float enter) && enter <= maxInteractDistance)
        {
            hitPoint = ray.GetPoint(enter);
            return true;
        }

        return false;
    }

    private void SetDragging(bool state)
    {
        if (isDragging == state) return;
        isDragging = state;
        OnDraggingStateChanged?.Invoke(isDragging);
    }

    private void ResetProgress()
    {
        currentSegment = 0;
        currentProgress = 0f;
        OnProgressUpdated?.Invoke(0f, waypoints[0].position);
    }

    private void Complete()
    {
        isCompleted = true;
        SetDragging(false);
        currentProgress = 1f;
        OnProgressUpdated?.Invoke(1f, waypoints[waypoints.Length - 1].position);
        OnCompleted?.Invoke();
    }

    public Vector3 GetWorldPositionAtProgress(float normalizedProgress)
    {
        if (waypoints == null || waypoints.Length == 0) return transform.position;
        if (waypoints.Length == 1) return waypoints[0].position;

        float scaled = Mathf.Clamp01(normalizedProgress) * (waypoints.Length - 1);
        int index = Mathf.Min(Mathf.FloorToInt(scaled), waypoints.Length - 2);
        float t = scaled - index;
        return Vector3.Lerp(waypoints[index].position, waypoints[index + 1].position, t);
    }

    private void OnDrawGizmosSelected()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        // Esfera verde en el punto de inicio obligatorio (waypoints[0])
        if (waypoints[0] != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(waypoints[0].position, startPointRadius);
        }

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] == null || waypoints[i + 1] == null) continue;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            Gizmos.color = new Color(0f, 1f, 1f, 0.35f);
            Gizmos.DrawWireSphere(waypoints[i].position, lateralTolerance);
        }
    }
}