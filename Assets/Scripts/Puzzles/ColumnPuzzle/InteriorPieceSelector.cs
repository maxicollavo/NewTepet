using UnityEngine;

[RequireComponent(typeof(Outline), typeof(BoxCollider))]
public class InteriorPieceSelector : MonoBehaviour
{
    [Header("Referencias")]
    public Transform columnTransform;
    [SerializeField] ColumnInteractManager interactManager;
    public Transform forward;
    public Transform lookAtTarget;

    [Header("Outline")]
    public string hoverHexColor = "#F39A32";
    public string selectedHexColor = "#8CFF68";

    private Outline outline;
    private BoxCollider coll;
    private Color hoverColor;
    private Color selectedColor;

    [HideInInspector] public bool isAligned;
    [HideInInspector] public bool hasWon;
    public bool IsSelected { get; private set; }
    private bool isHovered;

    private void Awake()
    {
        coll = GetComponent<BoxCollider>();
        SetupOutline();

        if (!ColorUtility.TryParseHtmlString(hoverHexColor, out hoverColor))
            hoverColor = new Color(0.95f, 0.60f, 0.20f);

        if (!ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor))
            selectedColor = Color.green;

        if (interactManager != null && !interactManager.interiorPieceSelected.ContainsKey(this))
        {
            interactManager.interiorPieceSelected.Add(this, false);
        }
    }

    private void OnDisable()
    {
        isHovered = false;
        IsSelected = false;
        DisableOutline();
    }

    private void SetupOutline()
    {
        outline = GetComponent<Outline>();

        // Si el Outline del padre abarca más de un Renderer, buscamos un Outline hijo con un solo Renderer
        if (outline != null && GetComponentsInChildren<Renderer>(true).Length > 1)
        {
            foreach (var o in GetComponentsInChildren<Outline>(true))
            {
                if (o == outline || o.GetComponentsInChildren<Renderer>(true).Length != 1)
                    continue;

                outline.enabled = false;
                outline = o;
                break;
            }
        }

        if (outline != null)
            outline.enabled = false;
    }

    private void OnMouseEnter()
    {
        if (hasWon) return;

        isHovered = true;

        if (!IsSelected)
        {
            EnableHoverOutline();
        }
    }

    private void OnMouseExit()
    {
        isHovered = false;

        if (!IsSelected)
        {
            DisableOutline();
        }
        else
        {
            EnableSelectedOutline();
        }
    }

    private void OnMouseDown()
    {
        if (hasWon || IsSelected) return;
        SelectPiece();
    }

    public void SelectPiece()
    {
        IsSelected = true;
        EnableSelectedOutline();

        if (interactManager != null && interactManager.interiorPieceSelected.ContainsKey(this))
        {
            interactManager.interiorPieceSelected[this] = true;
        }
    }

    public void DeselectPiece()
    {
        IsSelected = false;

        if (interactManager != null && interactManager.interiorPieceSelected.ContainsKey(this))
        {
            interactManager.interiorPieceSelected[this] = false;
        }

        if (isHovered && !hasWon)
        {
            EnableHoverOutline();
        }
        else
        {
            DisableOutline();
        }
    }

    // Mantenemos EnableOutline() original apuntando al color de seleccionado por compatibilidad
    public void EnableOutline()
    {
        EnableSelectedOutline();
    }

    public void DisableOutline()
    {
        if (outline != null)
            outline.enabled = false;
    }

    public void EnableHoverOutline()
    {
        if (outline == null) return;
        ChangeOutlineColor(hoverColor);
        outline.enabled = true;
    }

    public void EnableSelectedOutline()
    {
        if (outline == null) return;
        ChangeOutlineColor(selectedColor);
        outline.enabled = true;
    }

    private void ChangeOutlineColor(Color color)
    {
        outline.OutlineColor = color;
    }

    public void OnWin()
    {
        hasWon = true;
        IsSelected = false;
        DisableOutline();
        if (coll != null) coll.enabled = false;
    }
}