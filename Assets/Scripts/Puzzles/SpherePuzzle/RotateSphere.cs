using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class RotateSphere : MonoBehaviour, Interactor
{
    [Header("Interacción")]
    private Outline outline;
    private bool canUse = true;
    [HideInInspector] public bool hasWon;
    [HideInInspector] public bool onPuzzle;
    [SerializeField] ParticleSystem particle;
    [SerializeField] private float emissionIntensity;
    Material fillMat;
    private float fillAmount;
    private int fillCounter;
    public GameObject uiPuzzle;
    public float proximityTolerance;

    [Header("Rotación")]
    private Transform pivot;
    Animator anim;
    private bool isRotating;
    private int currentAllImageIndex = 0;

    [Header("Cinemachine")]
    [SerializeField] GameObject CM_PuzzleCamera;

    [Header("Puzzle")]
    [SerializeField] private SpherePuzzleManager puzzleManager;
    [SerializeField] private Transform[] winImagePoints;
    [SerializeField] private Transform[] allImages;

    [Header("Fills")]
    [SerializeField] float firstFillAmount;
    [SerializeField] float secondFillAmount;
    [SerializeField] float thirdFillAmount;
    [Tooltip("Valor de la esfera vacia. Depende de la altura de la esfera en el mundo")]
    [SerializeField] float emptyFillAmount = 0f;

    private int currentImageIndex = 0;
    private bool canScore = true;

    Transform child;

    private bool isTransitioning;

    [SerializeField] private Collider[] interactionColliders;

    private void OnEnable()
    {
        child = transform.GetChild(0);

        var renderer = child.GetComponent<MeshRenderer>();
        var materials = renderer.materials;

        if (materials.Length > 2)
        {
            Material[] trimmedMaterials = new Material[2];
            trimmedMaterials[0] = materials[0];
            trimmedMaterials[1] = materials[1];
            renderer.materials = trimmedMaterials;
        }

        fillMat = renderer.materials[1];
    }

    private void Awake()
    {
        outline = GetComponent<Outline>();
        pivot = GetComponent<Transform>();
        anim = GetComponent<Animator>();

        if (interactionColliders == null || interactionColliders.Length == 0)
        {
            interactionColliders = GetComponentsInChildren<Collider>();
        }
    }

    private void Start()
    {
        outline.enabled = false;

        winImagePoints = winImagePoints.OrderBy(p => p.name).ToArray();
        fillMat.SetFloat("_FillAmount", emptyFillAmount);
    }

    private Quaternion GetTargetRotationForImage(Transform targetImage)
    {
        Vector3 desiredDir = CM_PuzzleCamera.transform.position - pivot.position;
        desiredDir.y = 0;
        desiredDir.Normalize();

        Vector3 currentDir = targetImage.position - pivot.position;
        currentDir.y = 0;
        currentDir.Normalize();

        Quaternion neededRotation = Quaternion.FromToRotation(currentDir, desiredDir);
        return neededRotation * pivot.rotation;
    }

    private void Update()
    {
        if (!onPuzzle || hasWon || isTransitioning) return;

        if (!isRotating)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                int nextIndex = (currentAllImageIndex - 1 + allImages.Length) % allImages.Length;
                StartCoroutine(RotateToImageCoroutine(nextIndex));
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                int nextIndex = (currentAllImageIndex + 1) % allImages.Length;
                StartCoroutine(RotateToImageCoroutine(nextIndex));
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                CheckFrontImage();
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            StartCoroutine(ExitPuzzleCoroutine());
        }
    }

    private IEnumerator RotateToImageCoroutine(int targetIndex)
    {
        isRotating = true;
        currentAllImageIndex = targetIndex;

        Quaternion startRotation = pivot.rotation;
        Quaternion targetRotation = GetTargetRotationForImage(allImages[targetIndex]);

        float elapsed = 0f;

        while (elapsed < rotationDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / rotationDuration);
            pivot.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        pivot.rotation = targetRotation;
        isRotating = false;
    }

    public void Aiming()
    {
        if (!canUse || onPuzzle || hasWon || isTransitioning) return;

        EnableOutline();
    }

    public void EnableOutline()
    {
        outline.enabled = true;
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void Interact()
    {
        if (!canUse || onPuzzle || hasWon || isTransitioning) return;

        StartCoroutine(EnterPuzzleCoroutine());
    }

    private void SetInteractionColliders(bool state)
    {
        foreach (Collider col in interactionColliders)
        {
            if (col != null)
            {
                col.enabled = state;
            }
        }
    }

    private IEnumerator EnterPuzzleCoroutine()
    {
        if (isTransitioning || onPuzzle || hasWon) yield break;

        isTransitioning = true;
        canUse = false;
        onPuzzle = true;

        DisableOutline();
        SetInteractionColliders(false);

        HandsManager.Instance.SetPose(HandPose.Puzzle);
        yield return new WaitForSeconds(0.5f);

        TurnPuzzleCamera(true);

        yield return new WaitForSeconds(1.5f);

        if (allImages != null && allImages.Length > 0)
        {
            Transform closest = GetClosestImage();
            int detectedIndex = Array.IndexOf(allImages, closest);
            currentAllImageIndex = detectedIndex >= 0 ? detectedIndex : 0;
        }

        uiPuzzle.SetActive(true);

        NewEventManager.TriggerPuzzle();

        isTransitioning = false;
    }

    private IEnumerator ExitPuzzleCoroutine()
    {
        if (isTransitioning || !onPuzzle || isRotating) yield break;

        isTransitioning = true;
        onPuzzle = false;

        uiPuzzle.SetActive(false);
        DisableOutline();
        TurnPuzzleCamera(false);

        yield return new WaitForSeconds(1.5f);

        HandsManager.Instance.SetPose(HandPose.Gameplay);
        yield return new WaitForSeconds(0.5f);

        if (!hasWon)
        {
            canUse = true;
            SetInteractionColliders(true);
        }

        NewEventManager.TriggerGameplay();

        isTransitioning = false;
    }

    private void TurnPuzzleCamera(bool state)
    {
        if (state)
        {
            CM_PuzzleCamera.SetActive(true);
        }
        else
        {
            CM_PuzzleCamera.SetActive(false);
        }
    }

    [SerializeField] Animator mimicSphere;

    private void OnWinMethod()
    {
        canUse = false;
        hasWon = true;
        onPuzzle = false;

        uiPuzzle.SetActive(false);
        DisableOutline();
        SetInteractionColliders(false);

        mimicSphere.SetBool("CanStart", false);
        StartCoroutine(PrenderLineas()); // se prenden las lineas de arriba y abajo de las imagenes
        StartCoroutine(WinExitCoroutine());
    }

    private IEnumerator WinExitCoroutine()
    {
        isTransitioning = true;
        TurnPuzzleCamera(false);

        yield return new WaitForSeconds(1.5f);

        HandsManager.Instance.SetPose(HandPose.Gameplay);
        yield return new WaitForSeconds(0.5f);

        NewEventManager.TriggerGameplay();
        isTransitioning = false;
    }

    [Header("Lineas al ganar")]
    [SerializeField] Texture lineasEmision;
    [SerializeField] Color colorLineas = new Color(1f, 0.75f, 0.2f);
    [SerializeField] float intensidadLineas = 3f;

    private IEnumerator PrenderLineas()
    {
        if (lineasEmision == null || child == null) yield break;
        var mat = child.GetComponent<MeshRenderer>().materials[0];
        mat.SetTexture("_EmissionMap", lineasEmision);
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 1.2f;
            mat.SetColor("_EmissionColor", colorLineas * (intensidadLineas * Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
    }

    public enum SphereStates
    {
        Win,
        Idle,
        Loose
    }

    public void SetSphereMaterials(SphereStates state)
    {
        var renderer = child.GetComponent<MeshRenderer>();
        var materials = renderer.materials;

        Color emissionColor = Color.black;
        Color glassColor;

        switch (state)
        {
            case SphereStates.Win:
                materials[1].EnableKeyword("_EMISSION");
                emissionColor = new Color(1f, 235f / 255f, 0f) * emissionIntensity;
                glassColor = new Color(0f / 255f, 46f / 255f, 191f / 255f, 1f) * emissionIntensity;
                break;
            case SphereStates.Loose:
                materials[1].EnableKeyword("_EMISSION");
                emissionColor = Color.red * emissionIntensity;
                glassColor = Color.red * emissionIntensity;
                break;
            case SphereStates.Idle:
                materials[1].DisableKeyword("_EMISSION");
                glassColor = new Color(0f / 255f, 46f / 255f, 191f / 255f, 1f);
                break;
            default:
                materials[1].EnableKeyword("_EMISSION");
                emissionColor = materials[3].GetColor("_EmissionColor");
                glassColor = new Color(0f / 255f, 46f / 255f, 191f / 255f, 1f) * emissionIntensity;
                break;
        }

        if (state != SphereStates.Idle)
        {
            materials[1].SetColor("_EmissionColor", emissionColor);
        }

        materials[4].SetColor("_Color", glassColor);
        materials[4].SetFloat("_speed", 0.05f);

        renderer.materials = materials;
    }

    private Transform GetClosestImage()
    {
        float closestDistance = Mathf.Infinity;
        Transform closestImage = null;

        foreach (var image in allImages)
        {
            float distance = Vector3.Distance(image.position, CM_PuzzleCamera.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestImage = image;
            }
        }

        return closestImage;
    }

    private void RotateAndCenterCurrentImage()
    {
        var currentImage = GetClosestImage();
        pivot.rotation = GetTargetRotationForImage(currentImage);
    }

    private Coroutine fillRoutine;
    [Header("Sphere Settings")]
    [SerializeField] private float rotationDuration = 0.35f;
    [SerializeField] private float loseSpinDuration = 1.2f;
    [SerializeField] private int loseSpinTurns = 3;
    [SerializeField] float shaderLerpDuration;

    private void CheckFillAmount()
    {
        float targetFill = 0f;

        switch (fillCounter)
        {
            case 0:
                targetFill = emptyFillAmount;
                break;
            case 1:
                targetFill = firstFillAmount;
                break;
            case 2:
                targetFill = secondFillAmount;
                break;
            case 3:
                targetFill = thirdFillAmount;
                break;
            default:
                return;
        }

        if (fillRoutine != null)
            StopCoroutine(fillRoutine);

        fillRoutine = StartCoroutine(LerpFillAmount(targetFill));
    }

    private IEnumerator LerpFillAmount(float target)
    {
        float start = fillMat.GetFloat("_FillAmount");
        float speed = 1.4f;

        while (!Mathf.Approximately(start, target))
        {
            start = Mathf.MoveTowards(start, target, speed * 2 * Time.deltaTime);
            fillMat.SetFloat("_FillAmount", start);
            yield return null;
        }

        fillMat.SetFloat("_FillAmount", target);
    }

    private void CheckFrontImage()
    {
        if (!canScore || currentImageIndex >= winImagePoints.Length) return;

        RotateAndCenterCurrentImage();

        Transform currentImage = winImagePoints[currentImageIndex];
        float distance = Vector3.Distance(CM_PuzzleCamera.transform.position, currentImage.position);

        if (distance < proximityTolerance)
        {
            currentImageIndex++;
            fillCounter++;
            particle.Play();
            AudioManager.Instance.PlaySound("EsferaAcierto", 0.7f); // acierto

            if (currentImageIndex >= winImagePoints.Length)
            {
                canScore = false;
                puzzleManager.OnWin();
                OnWinMethod();
            }
        }
        else
        {
            AudioManager.Instance.PlaySound("Sonido Seco Magia", 0.7f); // error: la esfera se resetea
            StartCoroutine(FailedAttemptCoroutine());
        }

        CheckFillAmount();
    }

    public IEnumerator FailedAttemptCoroutine()
    {
        isRotating = true;
        canUse = false;
        currentImageIndex = 0;
        fillCounter = 0;

        int randomIndex = UnityEngine.Random.Range(0, allImages.Length);
        if (allImages.Length > 1 && randomIndex == currentAllImageIndex)
        {
            randomIndex = (randomIndex + 1) % allImages.Length;
        }

        currentAllImageIndex = randomIndex;

        Quaternion startRotation = pivot.rotation;
        Quaternion targetRotation = GetTargetRotationForImage(allImages[randomIndex]);

        float direction = UnityEngine.Random.value > 0.5f ? 1f : -1f;

        Vector3 startForward = startRotation * Vector3.forward;
        Vector3 targetForward = targetRotation * Vector3.forward;
        float signedDelta = Vector3.SignedAngle(startForward, targetForward, Vector3.up);

        if (direction > 0f && signedDelta < 0f) signedDelta += 360f;
        if (direction < 0f && signedDelta > 0f) signedDelta -= 360f;

        float totalAngle = signedDelta + (360f * loseSpinTurns * direction);

        float elapsed = 0f;
        while (elapsed < loseSpinDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / loseSpinDuration);
            float currentAngle = Mathf.Lerp(0f, totalAngle, t);
            pivot.rotation = Quaternion.AngleAxis(currentAngle, Vector3.up) * startRotation;
            yield return null;
        }

        pivot.rotation = targetRotation;
        canUse = true;
        isRotating = false;
    }
}
