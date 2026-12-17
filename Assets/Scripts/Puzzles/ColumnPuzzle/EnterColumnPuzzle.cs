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

    private void Start()
    {
        outline = GetComponent<Outline>();
        canInteract = true;
        outline.enabled = false;
        EnableColumnColliders(false);
    }

    public void Interact()
    {
        if (!canInteract) return;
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
        if (!canInteract) return;

        EnableOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void EnterPuzzle(bool state)
    {
        EnterPuzzleCamera(state);
        EnableColumnColliders(state);

        if (state)
        {
            NewEventManager.TriggerPuzzle();
            columnInteractManager.canRotate = true;
            ColumnUI.SetActive(true);
            if (cameraLookToggle != null && hasLookUp) cameraLookToggle.CanLook = true;
        }
        else
        {
            NewEventManager.TriggerGameplay();
            columnInteractManager.canRotate = false;
            if (cameraLookToggle != null && hasLookUp)
            {
                cameraLookToggle.CanLook = false;
                cameraLookToggle.ResetLookAt();
            }
            columnInteractManager.ClearSelection();
            ColumnUI.SetActive(false);
        }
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