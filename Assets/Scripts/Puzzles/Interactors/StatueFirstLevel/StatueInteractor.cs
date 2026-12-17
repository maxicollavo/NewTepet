using System;
using UnityEngine;

public class StatueInteractor : MonoBehaviour, Interactor
{
    public Action<StatueInteractor> InteractorAction;

    Outline outline;
    BoxCollider coll;

    private void Awake()
    {
        coll = GetComponent<BoxCollider>();
        outline = GetComponent<Outline>();
    }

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
        OnInteract();
    }

    void OnInteract()
    {
        DisableOutline();
        coll.enabled = false;
        InteractorAction?.Invoke(this);
    }
}
