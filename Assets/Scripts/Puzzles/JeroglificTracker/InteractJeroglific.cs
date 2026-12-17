using System;
using UnityEngine;

public class InteractJeroglific : MonoBehaviour, Interactor
{
    [SerializeField] Outline outline;

    private void Start()
    {
        outline.enabled = false;
    }

    void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Aiming()
    {
        EnableOutline();

        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        outline.enabled = false;

        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void Interact()
    {
        DisableOutline();
    }
}
