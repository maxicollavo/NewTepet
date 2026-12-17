using System.Collections;
using UnityEngine;

public class Ring : MonoBehaviour
{
    public int ringIndex;
    public bool isSelected { private get; set; }

    [Header("Outline")]
    public string hoverHexColor = "#F39A32";
    public string selectedHexColor = "#8CFF68";

    private Outline outline;
    private Color hoverColor;
    private Color selectedColor;
    private bool isHovered;

    private void Awake()
    {
        SetupOutline();

        if (!ColorUtility.TryParseHtmlString(hoverHexColor, out hoverColor))
            hoverColor = new Color(0.95f, 0.60f, 0.20f);

        if (!ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor))
            selectedColor = Color.green;
    }

    private void OnDisable()
    {
        isHovered = false;
        DisableOutline();
    }

    private void SetupOutline()
    {
        outline = GetComponent<Outline>();

        // PrimerAnillo tiene el outline en el padre y agarraba tambien el stand y la gema:
        // si hay un outline hijo que cubre solo el anillo, usamos ese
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

    public void OnStartRotation()
    {
        StartCoroutine(WaitRotation());
    }

    private IEnumerator WaitRotation()
    {
        DisableOutline();

        while (RingPuzzleManager.Instance.isRotating)
        {
            yield return null;
        }

        if (isSelected)
        {
            EnableSelectedOutline();
        }
        else if (isHovered && RingPuzzleManager.Instance.canInteract)
        {
            EnableHoverOutline();
            UIManager.Instance.ChangeCursorOnInteract(true);
        }
    }

    private void OnMouseDown()
    {
        if (!RingPuzzleManager.Instance.canInteract) return;

        RingPuzzleManager.Instance.SelectRing(ringIndex);
    }

    private void OnMouseEnter()
    {
        isHovered = true;

        if (!RingPuzzleManager.Instance.canInteract || isSelected) return;

        EnableHoverOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    private void OnMouseExit()
    {
        isHovered = false;

        if (!RingPuzzleManager.Instance.canInteract) return;

        if (!isSelected)
        {
            DisableOutline();
        }
        else
        {
            EnableSelectedOutline();
            UIManager.Instance.ChangeCursorOnInteract(false);
        }
    }

    public void DisableOutline()
    {
        if (outline != null)
            outline.enabled = false;

        if (UIManager.Instance != null)
            UIManager.Instance.ChangeCursorOnInteract(false);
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