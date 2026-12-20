using System.Collections;
using UnityEngine;

public class PressurePlateInteractor : MonoBehaviour, Interactor
{
    private Outline outline;
    private PressurePlateSpawnManager spawnManager;
    private Coroutine cannotEnterCoroutine;

    [SerializeField] private ObjectsToPick requiredObj = ObjectsToPick.Vase;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        spawnManager = GetComponent<PressurePlateSpawnManager>();
    }

    public void Aiming()
    {
        outline.enabled = true;
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void Interact()
    {
        PlateInteraction();
    }

    private void PlateInteraction()
    {
        if (PickedObjData.Instance.WasPicked(requiredObj) && PlateVase.HeldVase != null && spawnManager.CanPlaceVase())
        {
            spawnManager.PlaceVaseWithParabola(PlateVase.HeldVase, requiredObj);
        }
        else
        {
            if (cannotEnterCoroutine != null)
            {
                StopCoroutine(cannotEnterCoroutine);
            }
            cannotEnterCoroutine = StartCoroutine(CannotEnter());
        }
    }

    private IEnumerator CannotEnter()
    {
        AudioManager.Instance.PlaySound("uiInterface", 0.5f);
        outline.enabled = true;
        outline.OutlineColor = Color.red;
        yield return new WaitForSeconds(0.5f);
        outline.OutlineColor = new Color(1f, 0.98f, 0.404f, 1f);
        outline.enabled = false;
        cannotEnterCoroutine = null;
    }
}
