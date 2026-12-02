using UnityEngine;

public class ButtonBehaviour : MonoBehaviour
{
    private Renderer matRenderer;
    private string newColor = "#FFFFFF";
    private BoxCollider coll;

    private void Awake()
    {
        matRenderer = GetComponent<Renderer>();
        coll = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        NewEventManager.OnActivateElevatorButton += ButtonReaction;
    }

    private void OnDisable()
    {
        NewEventManager.OnActivateElevatorButton -= ButtonReaction;
    }

    private void ButtonReaction()
    {
        if (ColorUtility.TryParseHtmlString(newColor, out Color nuevoColor))
        {
            Material mat = matRenderer.material;

            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", nuevoColor);
            }
        }
        else
        {
            Debug.LogWarning("Código hexadecimal no válido: " + newColor);
        }

        coll.enabled = true;
    }
}