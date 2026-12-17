using System;
using UnityEngine;

// Se quitó [RequireComponent] para permitir piezas fijas sin Outline ni BoxCollider
public class RiverPiece : MonoBehaviour
{
    public Action<RiverPiece> OnPieceSelected;
    public RiverWaypoint currentWp;

    [Header("Settings")]
    [Tooltip("Marcar en true para la pieza fija que ya está en su posición ganadora")]
    public bool isFixed;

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
        // TryGetComponent es más seguro y evita basura en memoria si no existen
        TryGetComponent(out coll);
        bloom = GetComponent<BloomController>();

        if (isFixed)
        {
            OnPositionWinner = true;
            return; // Si es fija, no necesita configurar outlines ni colores
        }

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
        if (!TryGetComponent(out outline)) return;

        // Si el Outline del padre abarca más de un Renderer, buscamos un Outline hijo con un solo Renderer
        if (GetComponentsInChildren<Renderer>(true).Length > 1)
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
        if (isFixed) return;

        isHovered = true;

        if (!IsSelected)
        {
            EnableHoverOutline();
        }
    }

    private void OnMouseExit()
    {
        if (isFixed) return;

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
        if (isFixed || IsSelected) return;
        SelectedPiece();
    }

    public void SelectedPiece()
    {
        if (isFixed) return;

        IsSelected = true;
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound("SelectPiece");
            
        EnableSelectedOutline();
        OnPieceSelected?.Invoke(this);
    }

    public void DeselectPiece()
    {
        if (isFixed) return;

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
        if (outline == null || isFixed) return;
        ChangeOutlineColor(hoverColor);
        outline.enabled = true;
    }

    public void EnableSelectedOutline()
    {
        if (outline == null || isFixed) return;
        ChangeOutlineColor(selectedColor);
        outline.enabled = true;
    }

    private void ChangeOutlineColor(Color color)
    {
        if (outline != null)
            outline.OutlineColor = color;
    }
}