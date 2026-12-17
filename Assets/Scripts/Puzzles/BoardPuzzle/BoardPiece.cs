using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BoardPiece : MonoBehaviour
{
    public Action<BoardPiece> OnPieceSelected;
    public BoardWaypoint currentWp;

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

    private void Awake()
    {
        coll = GetComponent<BoxCollider>();
        SetupOutline();

        if (!ColorUtility.TryParseHtmlString(hoverHexColor, out hoverColor))
            hoverColor = new Color(0.95f, 0.60f, 0.20f); // Fallback naranja

        if (!ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor))
            selectedColor = Color.green; // Fallback verde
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

        // Si el mouse sigue encima al deseleccionar, vuelve al color de hover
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