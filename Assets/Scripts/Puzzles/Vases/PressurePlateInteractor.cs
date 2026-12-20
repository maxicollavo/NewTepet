using UnityEngine;

public class PressurePlateInteractor : MonoBehaviour, Interactor
{
    private Outline outline;
    private PressurePlateSpawnManager spawnManager;

    [SerializeField] private ObjectsToPick requiredObj = ObjectsToPick.Vase;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        spawnManager = GetComponent<PressurePlateSpawnManager>();
    }

    private void Start()
    {
        outline.enabled = false;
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
        if (PickedObjData.Instance.WasPicked(requiredObj) && PlateVase.HeldVase != null)
        {
            if (spawnManager.TrySpawnVase(PlateVase.HeldVase))
            {
                PickedObjData.Instance.MarkAsThrowed(requiredObj, true);
                AudioManager.Instance.PlaySound("Grab");
            }
        }
    }
}
