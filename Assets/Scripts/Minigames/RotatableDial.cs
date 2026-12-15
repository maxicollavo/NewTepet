using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RotatableDial : MonoBehaviour
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    [Header("Configuración")]
    public bool canRotateDial = true;
    public RotationAxis rotationAxis = RotationAxis.Z;
    public Space rotationSpace = Space.Self;
    public float minCenterRadius = 0.05f;

    private Camera cam;
    private float startAngle;
    private bool isDragging;

    private Vector3 dragAxisWorld;
    private Vector3 dragRefDir;

    private static RotatableDial currentlySelectedDial;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnMouseDown()
    {
        if (!canRotateDial)
        {
            return;
        }

        if (cam == null)
            cam = Camera.main;

        dragAxisWorld = rotationSpace == Space.Self
            ? transform.TransformDirection(GetAxisVector()).normalized
            : GetAxisVector().normalized;

        // Fijamos una referencia estable en el plano al iniciar el drag
        dragRefDir = Vector3.ProjectOnPlane(
            rotationSpace == Space.Self ? transform.up : Vector3.up,
            dragAxisWorld
        );

        if (dragRefDir.sqrMagnitude < 0.0001f)
        {
            dragRefDir = Vector3.ProjectOnPlane(
                rotationSpace == Space.Self ? transform.right : Vector3.right,
                dragAxisWorld
            );
        }

        dragRefDir.Normalize();

        if (!TryGetPointerAngle(out startAngle))
            return;

        isDragging = true;
        currentlySelectedDial = this;
    }

    private void OnMouseDrag()
    {
        if (!canRotateDial || !isDragging)
            return;

        if (!TryGetPointerAngle(out float currentAngle))
            return;

        float deltaAngle = Mathf.DeltaAngle(startAngle, currentAngle);
        if (Mathf.Abs(deltaAngle) < 0.001f)
            return;

        transform.Rotate(GetAxisVector() * deltaAngle, rotationSpace);
        startAngle = currentAngle;
    }

    private void OnMouseUp()
    {
        if (!isDragging)
            return;

        isDragging = false;
        if (currentlySelectedDial == this)
        {
            currentlySelectedDial = null;
        }
    }

    private Vector3 GetAxisVector()
    {
        switch (rotationAxis)
        {
            case RotationAxis.X: return Vector3.right;
            case RotationAxis.Y: return Vector3.up;
            default: return Vector3.forward;
        }
    }

    private bool TryGetPointerAngle(out float angle)
    {
        angle = 0f;
        if (cam == null) return false;

        Plane rotationPlane = new Plane(dragAxisWorld, transform.position);
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (!rotationPlane.Raycast(ray, out float enter))
            return false;

        Vector3 hitPoint = ray.GetPoint(enter);
        Vector3 radialDir = Vector3.ProjectOnPlane(hitPoint - transform.position, dragAxisWorld);

        if (radialDir.sqrMagnitude < minCenterRadius * minCenterRadius)
            return false;

        radialDir.Normalize();
        angle = Vector3.SignedAngle(dragRefDir, radialDir, dragAxisWorld);
        return true;
    }
}