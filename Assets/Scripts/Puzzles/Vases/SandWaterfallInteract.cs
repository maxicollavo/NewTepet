using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class SandWaterfallInteract : MonoBehaviour, Interactor
{
    private Outline outline;
    private Color originalColor;

    [Header("VFX Arena")]
    [SerializeField] private VisualEffect sandVFX;
    [ColorUsage(true, true)][SerializeField] private Color highlightSandColor = new Color(2.5f, 1.6f, 0.3f, 1f);
    [ColorUsage(true, true)][SerializeField] private Color errorSandColor = new Color(2.5f, 0.2f, 0.2f, 1f);

    private Gradient originalSandGradient;
    private Gradient highlightSandGradient;
    private Gradient errorSandGradient;
    private const string COLOR_PROPERTY = "Color de la arena";
    private bool isFlashingError;

    [Header("Configuración")]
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

        if (sandVFX != null && sandVFX.HasGradient(COLOR_PROPERTY))
        {
            originalSandGradient = sandVFX.GetGradient(COLOR_PROPERTY);
            highlightSandGradient = CreateSolidGradient(highlightSandColor);
            errorSandGradient = CreateSolidGradient(errorSandColor);
        }
    }

    private Gradient CreateSolidGradient(Color color)
    {
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(color.a, 0f), new GradientAlphaKey(color.a, 1f) }
        );
        return grad;
    }

    public void Aiming()
    {
        if (!isFlashingError)
        {
            if (outline != null)
            {
                outline.OutlineColor = originalColor;
                outline.enabled = true;
            }

            SetSandGradient(highlightSandGradient);
        }

        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        if (isFlashingError) return;

        if (outline != null) outline.enabled = false;
        SetSandGradient(originalSandGradient);
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void Interact()
    {
        // Verificamos que el jugador tenga una vasija en la mano
        if (!PickedObjData.Instance.WasPicked(requiredObj) || PlateVase.HeldVase == null)
        {
            if (!isFlashingError)
                StartCoroutine(FeedbackError());
            return;
        }

        // Intentamos llenarla +1 nivel
        if (PlateVase.HeldVase.TryFillSand())
        {
            // Se llenó un nivel (1, 2 o 3)
            AudioManager.Instance.PlaySound("Grab");
            Debug.Log($"Vasija (Index {PlateVase.HeldVase.vaseIndex}) llenada. Nivel actual: {PlateVase.HeldVase.sandLevel}/3");
        }
        else
        {
            // Ya está al máximo (3/3)
            if (!isFlashingError)
                StartCoroutine(FeedbackError());
            Debug.Log("La vasija ya está llena al máximo (3/3).");
        }
    }

    private IEnumerator FeedbackError()
    {
        isFlashingError = true;
        AudioManager.Instance.PlaySound("uiInterface", 0.5f);

        if (outline != null)
        {
            outline.enabled = true;
            outline.OutlineColor = Color.red;
        }
        SetSandGradient(errorSandGradient);

        yield return new WaitForSeconds(0.5f);

        if (outline != null)
        {
            outline.OutlineColor = originalColor;
            outline.enabled = false;
        }
        SetSandGradient(originalSandGradient);
        isFlashingError = false;
    }

    private void SetSandGradient(Gradient gradient)
    {
        if (sandVFX != null && gradient != null && sandVFX.HasGradient(COLOR_PROPERTY))
        {
            sandVFX.SetGradient(COLOR_PROPERTY, gradient);
        }
    }
}
