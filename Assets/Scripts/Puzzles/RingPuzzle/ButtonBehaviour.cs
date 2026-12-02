using System;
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

    private void Start()
    {
        EventManager.Instance.Register(GameEventTypes.OnLaserDone, OnButtonReaction);
    }

    private void OnDestroy()
    {
        EventManager.Instance.Unregister(GameEventTypes.OnLaserDone, OnButtonReaction);
    }

    private void OnButtonReaction(object sender, EventArgs e)
    {
        ButtonReaction();
    }

    private void ButtonReaction()
    {
        /*Cambio de material del botón*/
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

        /*Activación de box collider*/
        coll.enabled = true;
    }
}
