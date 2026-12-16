using System.Collections;
using UnityEngine;

public class Ring : MonoBehaviour
{
    public int ringIndex;
    public bool isSelected { private get; set; }

    private Outline outline;

    private Color hoverColor;
    private Color selectedColor;

    public Material ringMaterialShader;
    private void Awake()
    {
        outline = GetComponent<Outline>();
        // PrimerAnillo tiene el outline en el padre y agarraba tambien el stand y la gema:
        // si hay un outline hijo que cubre solo el anillo, usamos ese
        if (outline != null && GetComponentsInChildren<Renderer>(true).Length > 1)
        {
            foreach (var o in GetComponentsInChildren<Outline>(true))
            {
                if (o == outline || o.GetComponentsInChildren<Renderer>(true).Length != 1) continue;
                outline.enabled = false;
                outline = o;
                break;
            }
        }
        outline.enabled = false;

        ColorUtility.TryParseHtmlString("#FFFA67", out hoverColor);
        ColorUtility.TryParseHtmlString("#FF0003", out selectedColor);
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
    }

    private void OnMouseDown()
    {
        if (!RingPuzzleManager.Instance.canInteract) return;

        RingPuzzleManager.Instance.SelectRing(ringIndex);
    }

    private void OnMouseEnter()
    {
        if (!RingPuzzleManager.Instance.canInteract || isSelected) return;

        EnableHoverOutline();
        UIManager.Instance.ChangeCursor(true);
    }

    private void OnMouseExit()
    {
        if (!RingPuzzleManager.Instance.canInteract || isSelected) return;

        DisableOutline();
    }

    public void DisableOutline()
    {
        outline.enabled = false;
        UIManager.Instance.ChangeCursor(false);

    }

    public void EnableHoverOutline()
    {
        ChangeOutlineColor(hoverColor);
        outline.enabled = true;
    }

    public void EnableSelectedOutline()
    {
        ChangeOutlineColor(selectedColor);
        outline.enabled = true;
    }

    private void ChangeOutlineColor(Color color)
    {
        outline.OutlineColor = color;
    }

}