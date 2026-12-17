using System;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class PuzzleInteractor : MonoBehaviour, Interactor
{
    public Action<PuzzleInteractor> PuzzleAction;
    [HideInInspector]
    public Outline outline;

    private void Awake()
    {
        if (outline == null)
            outline = GetComponent<Outline>();
    }

    private void Start()
    {
        if (outline != null)
            outline.enabled = false;
    }

    public void Interact()
    {
        PuzzleMethod();
    }

    public void PuzzleMethod()
    {
        PuzzleAction?.Invoke(this);
    }

    public void DisableOutline()
    {
        if (outline != null)
            outline.enabled = false;

        if (UIManager.Instance != null)
            UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void EnableOutline()
    {
        if (outline != null)
            outline.enabled = true;
    }

    public void Aiming()
    {
        EnableOutline();

        if (UIManager.Instance != null)
            UIManager.Instance.ChangeCursorOnInteract(true);
    }
}