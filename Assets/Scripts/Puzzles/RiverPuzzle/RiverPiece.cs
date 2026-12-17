using System;
using UnityEngine;

[RequireComponent(typeof(Outline), typeof(BoxCollider))]
public class RiverPiece : MonoBehaviour
{
    public Action<RiverPiece> OnPieceSelected;
    public RiverWaypoint currentWp;

    [Header("Outline")]
    public string hoverHexColor = "#F39A32";
    public string selectedHexColor = "#8CFF68";

    private Outline outline;
    private Color hoverColor;
    private Color selectedColor;

    [HideInInspector]
    public BoxCollider coll;

    public bool IsSelected;
    public bool OnPositionWinner;
    private bool isHovered;

    [HideInInspector] 
    public BloomController bloom { get; private set; }

    private void Awake()
    {
        coll = GetComponent<BoxCollider>();
        bloom = GetComponent<BloomController>();
        SetupOutline();

        if (!ColorUtility.TryParseHtmlString(hoverHexColor, out hoverColor))
            hoverColor = new Color(0.95f, 0.60f, 0.20f);

        if (!ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor))
            selectedColor = Color.green;
    }

    private void Start()
    {
        if (currentWp != null)
            transform.position = currentWp.transform.position;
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
        if (IsSelected) return;
        SelectedPiece();
    }

    public void SelectedPiece()
    {
        IsSelected = true;
        AudioManager.Instance.PlaySound("SelectPiece");
        EnableSelectedOutline();
        OnPieceSelected?.Invoke(this);
    }

    public void DeselectPiece()
    {
        IsSelected = false;

        if (isHovered)
        {
            EnableHoverOutline();
        }
        else
        {
            DisableOutline();
        }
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
}