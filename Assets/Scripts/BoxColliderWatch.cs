using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BoxColliderWatch : MonoBehaviour
{
    [Tooltip("Si está activo, pausa el Editor en el frame exacto en que se apaga el BoxCollider.")]
    public bool pauseEditorOnDisable = false;

    private BoxCollider boxCollider;
    private bool wasEnabled;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
        wasEnabled = boxCollider.enabled;
    }

    private void Update()
    {
        if (boxCollider == null) return;

        bool isEnabled = boxCollider.enabled;

        if (wasEnabled && !isEnabled)
        {
            Debug.LogWarning(
                $"[BoxColliderWatch] '{name}' tuvo su BoxCollider desactivado (enabled: true -> false) en frame {Time.frameCount} (t={Time.time:F2}s).\nStackTrace:\n{Environment.StackTrace}",
                this
            );

            if (pauseEditorOnDisable)
                Debug.Break();
        }

        wasEnabled = isEnabled;
    }
}