using System;
using System.Collections;
using UnityEngine;

public class EnterRingPuzzle : MonoBehaviour, Interactor
{
    Outline outline;
    BoxCollider coll;

    [SerializeField] GameObject CM_PuzzleCamera;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        coll = GetComponent<BoxCollider>();
    }
    private void Start()
    {
        outline.enabled = false;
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
    void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Interact()
    {
        StartCoroutine(EnterPuzzleCoroutine());
    }

    private IEnumerator EnterPuzzleCoroutine()
    {
        coll.enabled = false;
        TurnPuzzleCamera(true);
        DisableOutline();
        yield return new WaitForSeconds(1.5f);
        NewEventManager.TriggerPuzzle();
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
}
