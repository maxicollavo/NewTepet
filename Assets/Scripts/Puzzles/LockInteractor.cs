using System.Collections.Generic;
using System;
using UnityEngine;

public class LockInteractor : MonoBehaviour, Interactor
{
    [SerializeField] GameObject playerCam;
    [SerializeField] GameObject lockCam;

    [HideInInspector]
    public bool OnLock;

    [SerializeField] Outline outline;

    private void Start()
    {
        outline.enabled = false;
    }

    public void LockDisabled()
    {
        NewEventManager.TriggerGameplay();
        OnLock = false;
        playerCam.SetActive(true);
        lockCam.SetActive(false);
    }

    public void Interact()
    {
        NewEventManager.TriggerPuzzle();
        DisableOutline();
        OnLock = true;
        lockCam.SetActive(true);
        playerCam.SetActive(false);
    }

    public void DisableOutline()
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
    }
}