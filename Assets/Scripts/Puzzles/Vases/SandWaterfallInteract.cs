using System.Collections;
using UnityEngine;

public class SandWaterfallInteract : MonoBehaviour, Interactor
{
    private Outline outline;
    private Color originalColor;

    [SerializeField] private ObjectsToPick requiredObj = ObjectsToPick.Vase;

    private void Awake()
    {
        outline = GetComponent<Outline>();
    }

    private void Start()
    {
        if (outline != null)
        {
            outline.enabled = false;
            originalColor = outline.OutlineColor;
        }
    }

    public void Aiming()
    {
        if (outline != null) outline.enabled = true;
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        if (outline != null) outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void Interact()
    {
        // Verificamos que el jugador tenga una vasija en la mano
        if (!PickedObjData.Instance.WasPicked(requiredObj) || PlateVase.HeldVase == null)
        {
            StartCoroutine(FeedbackError());
            return;
        }

        // Intentamos llenarla +1 nivel
        if (PlateVase.HeldVase.TryFillSand())
        {
            // Se llenó un nivel (1, 2 o 3)
            AudioManager.Instance.PlaySound("Grab"); // Reemplaza por tu sonido de arena si tienes uno
            Debug.Log($"Vasija (Index {PlateVase.HeldVase.vaseIndex}) llenada. Nivel actual: {PlateVase.HeldVase.sandLevel}/3");

            // Si además tienes un modelo de vasija en HandInventory con niveles visuales en la mano,
            // aquí puedes actualizarlo usando PlateVase.HeldVase.sandLevel.
        }
        else
        {
            // Ya está al máximo (3/3)
            StartCoroutine(FeedbackError());
            Debug.Log("La vasija ya está llena al máximo (3/3).");
        }
    }

    private IEnumerator FeedbackError()
    {
        AudioManager.Instance.PlaySound("uiInterface", 0.5f);
        if (outline != null)
        {
            outline.enabled = true;
            outline.OutlineColor = Color.red;
            yield return new WaitForSeconds(0.5f);
            outline.OutlineColor = originalColor;
            outline.enabled = false;
        }
    }
}
