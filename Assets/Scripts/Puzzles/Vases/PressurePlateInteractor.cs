using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlateInteractor : MonoBehaviour, Interactor
{
    Outline outline;

    [SerializeField] ObjectsToPick requiredObj;

    private void Awake()
    {
        outline = GetComponent<Outline>();
    }

    public void Aiming()
    {
        outline.enabled = true;
    }

    public void DisableOutline()
    {
        outline.enabled = false;
    }

    public void Interact()
    {
        PlateInteraction();
    }

    private void PlateInteraction()
    {
        if (PickedObjData.Instance.WasPicked(requiredObj))
        {

        }
    }
}
