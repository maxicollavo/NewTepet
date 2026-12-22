using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void StartBoundaries()
    {
        BoundariesOn();
    }

    private void BoundariesOn()
    {
        foreach (GameObject go in boundaries)
        {
            go.SetActive(true);
        }

        StartCoroutine(BoundariesOff());
    }

    private IEnumerator BoundariesOff()
    {
        yield return new WaitForSeconds(10f);
        foreach (GameObject go in boundaries)
        {
            go.SetActive(false);
        }
    }

    public void Interact()
    {
        StartBoundaries();
        NewEventManager.TriggerElevatorButtonPressed();
        AudioManager.Instance?.PlaySound("Ascensor bajando", 0.9f);
        activateElevator.SetTrigger("Activate");
        coll.enabled = false;
    }
}
