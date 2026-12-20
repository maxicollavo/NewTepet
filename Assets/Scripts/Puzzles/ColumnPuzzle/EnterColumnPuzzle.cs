using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class EnterColumnPuzzle : MonoBehaviour, Interactor
{
    [SerializeField] List<ColumnSelected> columns;
    [SerializeField] GameObject CM_PuzzleCamera;
    [SerializeField] GameObject ColumnUI;
    [SerializeField] ColumnInteractManager columnInteractManager;
    [SerializeField] Lvl3_ColumnPuzzleCameraBehaviour cameraLookToggle;
    Outline outline;

    [HideInInspector] public bool canInteract;
    [SerializeField] private bool hasLookUp;

    private bool isTransitioning;
    private bool inPuzzle;

    private void Start()
    {
        outline = GetComponent<Outline>();
        canInteract = true;
        outline.enabled = false;
        EnableColumnColliders(false);
    }

    public void Interact()
    {
        if (!canInteract || isTransitioning || inPuzzle) return;
        EnterPuzzle(true);
    }

    public void DisableOutline()
    {
        outline.enabled = false;

        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Aiming()
    {
        if (!canInteract || isTransitioning || inPuzzle) return;

        EnableOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void EnterPuzzle(bool state)
    {
        if (isTransitioning) return;

        if (state)
        {
            if (inPuzzle) return;
            StartCoroutine(EnterPuzzleCoroutine());
        }
        else
        {
            if (!inPuzzle) return;
            StartCoroutine(ExitPuzzleCoroutine());
        }
    }

    private IEnumerator EnterPuzzleCoroutine()
    {
        isTransitioning = true;
        inPuzzle = true;
        canInteract = false;
        DisableOutline();

        NewEventManager.TriggerFreeze(true);
        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Puzzle);
        HandsManager.Instance.LockPose = true;
        yield return new WaitForSeconds(0.5f);

        EnterPuzzleCamera(true);
        yield return new WaitForSeconds(1.5f);

        EnableColumnColliders(true);
        NewEventManager.TriggerPuzzle();
        columnInteractManager.canRotate = true;
        ColumnUI.SetActive(true);
        if (cameraLookToggle != null && hasLookUp) cameraLookToggle.CanLook = true;

        isTransitioning = false;
    }

    private IEnumerator ExitPuzzleCoroutine()
    {
        isTransitioning = true;
        inPuzzle = false;

        columnInteractManager.canRotate = false;
        if (cameraLookToggle != null && hasLookUp)
        {
            cameraLookToggle.CanLook = false;
            cameraLookToggle.ResetLookAt();
        }
        columnInteractManager.ClearSelection();
        ColumnUI.SetActive(false);

        EnableColumnColliders(false);
        EnterPuzzleCamera(false);

        yield return new WaitForSeconds(1.5f);

        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Gameplay);
        yield return new WaitForSeconds(0.5f);

        NewEventManager.TriggerFreeze(false);
        NewEventManager.TriggerGameplay();

        canInteract = !columnInteractManager.hasWon;
        isTransitioning = false;
    }

    private void EnterPuzzleCamera(bool state)
    {
        CM_PuzzleCamera.SetActive(state);
    }

    private void EnableColumnColliders(bool state)
    {
        foreach (var column in columns)
        {
            if (columnInteractManager.hasWon) return;

            column.coll.enabled = state;
        }
    }
}
