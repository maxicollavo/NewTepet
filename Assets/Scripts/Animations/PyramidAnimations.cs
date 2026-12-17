using System.Collections;
using UnityEngine;

public class PyramidAnimations : MonoBehaviour
{
    [Header("State")]
    public bool isFloating = true;

    [Header("Startup Delay")]
    [Tooltip("Segundos que espera tras encenderse antes de empezar a flotar/rotar.")]
    public float startDelay = 1.5f;

    [Tooltip("Si está activo, usa tiempo real (útil si Time.timeScale es 0 durante una cinemática).")]
    public bool useUnscaledTime = true;

    [Header("Idle Floating Settings")]
    [Tooltip("Speed of the up and down cycle")]
    public float frequency = 3f;

    [Tooltip("Maximum vertical distance in meters")]
    public float amplitude = 0.04f;

    [Tooltip("How fast it returns to its resting position when stopped")]
    public float transitionSmoothing = 5f;

    [Header("Optional Rotation")]
    public float rotationSpeed = 50f;

    [Header("Interaction Animation")]
    [Tooltip("Local direction and distance the pyramid moves when interacting (Z is forward)")]
    public Vector3 interactDirection = new Vector3(0f, 0f, 0.25f);

    [Tooltip("Total duration of the forward-and-back interaction motion")]
    public float interactDuration = 0.5f;

    [Header("Posicion")]
    [Tooltip("Donde flota la piramide respecto del brazo. Se puede mover en Play para probar; despues copiar el valor al Transform")]
    public Vector3 initialLocalPosition;
    private Quaternion initialLocalRotation;
    private float floatingFactor = 1f;

    private bool canAnimate = false;
    private bool isPaused = false;
    private float animTime = 0f;

    private Vector3 interactOffset = Vector3.zero;
    private Coroutine interactCoroutine;
    private Coroutine delayCoroutine;

    void OnEnable()
    {
        NewEventManager.OnPaused += HandlePaused; 

        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;
        interactOffset = Vector3.zero;
        animTime = 0f;
        canAnimate = false;

        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
        }
        delayCoroutine = StartCoroutine(EnableAnimationAfterDelay());
    }

    void OnDisable()
    {
        NewEventManager.OnPaused -= HandlePaused;

        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
            delayCoroutine = null;
        }

        if (interactCoroutine != null)
        {
            StopCoroutine(interactCoroutine);
            interactCoroutine = null;
        }

        canAnimate = false;
    }

    private void HandlePaused(bool paused)
    {
        isPaused = paused;
    }

    private IEnumerator EnableAnimationAfterDelay()
    {
        if (startDelay > 0f)
        {
            float elapsed = 0f;
            while (elapsed < startDelay)
            {
                if (!isPaused)
                {
                    elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                }
                yield return null;
            }
        }

        initialLocalPosition = transform.localPosition;
        initialLocalRotation = transform.localRotation;
        animTime = 0f;
        canAnimate = true;
        delayCoroutine = null;
    }

    void Update()
    {
        if (!canAnimate || isPaused) return;

        float delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        animTime += delta;

        float targetFactor = isFloating ? 1f : 0f;
        floatingFactor = Mathf.MoveTowards(floatingFactor, targetFactor, delta * transitionSmoothing);

        float yFloatOffset = Mathf.Sin(animTime * frequency) * amplitude * floatingFactor;
        Vector3 floatOffset = new Vector3(0f, yFloatOffset, 0f);

        transform.localPosition = initialLocalPosition + floatOffset + interactOffset;

        if (floatingFactor > 0.01f)
        {
            transform.Rotate(Vector3.up, rotationSpeed * floatingFactor * delta, Space.Self);
        }
        else
        {
            transform.localRotation = Quaternion.Slerp(transform.localRotation, initialLocalRotation, delta * transitionSmoothing);
        }
    }

    public void PlayInteractAnimation()
    {
        if (!gameObject.activeInHierarchy || !canAnimate || isPaused) return;

        if (interactCoroutine != null)
        {
            StopCoroutine(interactCoroutine);
        }
        interactCoroutine = StartCoroutine(InteractRoutine());
    }

    private IEnumerator InteractRoutine()
    {
        float elapsed = 0f;
        float delta;

        while (elapsed < interactDuration)
        {
            if (isPaused)
            {
                yield return null;
                continue;
            }

            delta = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            elapsed += delta;
            float normalizedTime = Mathf.Clamp01(elapsed / interactDuration);

            float curve = Mathf.Sin(normalizedTime * Mathf.PI);
            interactOffset = interactDirection * curve;

            yield return null;
        }

        interactOffset = Vector3.zero;
        interactCoroutine = null;
    }

    public void StartFloating() => isFloating = true;
    public void StopFloating() => isFloating = false;
}
