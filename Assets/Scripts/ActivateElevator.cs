using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateElevator : MonoBehaviour, Interactor
{
    Outline outline;
    BoxCollider coll;
    [SerializeField] List<GameObject> boundaries;
    [SerializeField] Animator activateElevator;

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
    }

    public void DisableOutline()
    {
        outline.enabled = false;
    }
    void EnableOutline()
    {
        outline.enabled = true;
    }

    private IEnumerator BoundariesOff()
    {
        yield return new WaitForSeconds(5f);
        foreach (GameObject go in boundaries)
        {
            go.SetActive(false);
        }
    }

    public void Interact()
    {
        StartCoroutine(BoundariesOff());
        NewEventManager.TriggerElevatorButtonPressed();
        activateElevator.SetTrigger("Activate");
        coll.enabled = false;
    }
}
