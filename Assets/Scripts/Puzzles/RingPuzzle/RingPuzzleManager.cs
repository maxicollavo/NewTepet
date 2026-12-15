using System.Collections;
using UnityEngine;

public class RingPuzzleManager : MonoBehaviour
{
    public static RingPuzzleManager Instance;
    public RingPuzzleController controller;

    [SerializeField] private Ring[] rings;

    [HideInInspector] public bool canInteract { get; set; }
    [HideInInspector] public bool isRotating { get; private set; }

    [SerializeField] private float rotationDuration = 2f;
    private int currentSelectedRing = -1;

    [SerializeField] AudioSource rotationSound;

    [SerializeField] Laser laser;
    private bool hasWon;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator BlinkRingsForWin(float totalDuration, int loops)
    {
        if (rings == null || rings.Length == 0 || loops <= 0)
            yield break;

        DisableAllOutlines();

        float secondsPerLight = totalDuration / (rings.Length * loops);

        for (int loop = 0; loop < loops; loop++)
        {
            for (int i = 0; i < rings.Length; i++)
            {
                if (rings[i] == null) continue;

                Outline outline = rings[i].GetComponent<Outline>();
                if (outline == null) continue;

                Color previousColor = outline.OutlineColor;
                outline.OutlineColor = Color.green;
                outline.enabled = true;

                yield return new WaitForSeconds(secondsPerLight);

                outline.enabled = false;
                outline.OutlineColor = previousColor;
            }
        }

        DisableAllOutlines();
    }

    private void Update()
    {
        if (!canInteract || hasWon) return;

        if (laser != null)
        {
            hasWon = laser.hasWon;
            if (hasWon)
            {
                Win();
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            if (rotationSound != null) rotationSound.Play();
            RotateSelectedRing(45f);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            if (rotationSound != null) rotationSound.Play();
            RotateSelectedRing(-45f);
        }
    }

    public void SelectRing(int index)
    {
        if (rings == null || index < 0 || index >= rings.Length) return;

        if (currentSelectedRing >= 0 && currentSelectedRing < rings.Length && rings[currentSelectedRing] != null)
        {
            rings[currentSelectedRing].isSelected = false;
            rings[currentSelectedRing].DisableOutline();
        }

        currentSelectedRing = index;

        if (rings[currentSelectedRing] != null)
        {
            rings[currentSelectedRing].isSelected = true;
            rings[currentSelectedRing].EnableSelectedOutline();
        }
    }

    private void RotateSelectedRing(float amount)
    {
        if (isRotating) return;

        if (currentSelectedRing < 0 || rings == null || currentSelectedRing >= rings.Length) return;
        if (rings[currentSelectedRing] == null) return;

        StartCoroutine(
            RotateRing(
                rings[currentSelectedRing].transform.parent,
                amount
            )
        );
    }

    private IEnumerator RotateRing(Transform ringTransform, float amount)
    {
        if (ringTransform == null) yield break;

        isRotating = true;
        canInteract = false;

        if (currentSelectedRing >= 0 && currentSelectedRing < rings.Length && rings[currentSelectedRing] != null)
            rings[currentSelectedRing].OnStartRotation();

        DisableAllOutlines();

        Quaternion startRotation = ringTransform.localRotation;

        float targetY = ringTransform.localEulerAngles.y + amount;

        Quaternion targetRotation = Quaternion.Euler(
            ringTransform.localEulerAngles.x,
            targetY,
            ringTransform.localEulerAngles.z
        );

        float time = 0f;

        while (time < rotationDuration)
        {
            time += Time.deltaTime;

            ringTransform.localRotation = Quaternion.Lerp(
                startRotation,
                targetRotation,
                time / rotationDuration
            );

            yield return null;
        }

        ringTransform.localRotation = targetRotation;

        if (currentSelectedRing >= 0 && currentSelectedRing < rings.Length && rings[currentSelectedRing] != null)
        {
            rings[currentSelectedRing].EnableSelectedOutline();
        }

        canInteract = true;
        isRotating = false;
    }

    public void DeselectAll()
    {
        currentSelectedRing = -1;

        if (rings == null) return;

        foreach (Ring ring in rings)
        {
            if (ring == null) continue;
            ring.isSelected = false;
            ring.DisableOutline();
        }
    }

    private void DisableAllOutlines()
    {
        if (rings == null) return;

        foreach (Ring ring in rings)
        {
            if (ring == null) continue;

            ring.isSelected = false;
            ring.DisableOutline();

            if (ring.TryGetComponent<Outline>(out Outline outline))
            {
                outline.enabled = false;
            }
        }
    }

    private void Win()
    {
        StartCoroutine(WinCoroutine());
    }

    private IEnumerator WinCoroutine()
    {
        canInteract = false;
        DeselectAll();

        yield return StartCoroutine(BlinkRingsForWin(1.5f, 2));
        DisableAllOutlines();

        if (controller != null)
        {
            yield return StartCoroutine(controller.ExitPuzzle(false));
            controller.enabled = false;
        }

        NewEventManager.TriggerEnableElevatorButton();
    }
}