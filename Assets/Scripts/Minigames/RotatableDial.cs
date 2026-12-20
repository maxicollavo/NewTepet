using System.Collections;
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

    [Header("Giro por teclas (A / D)")]
    public float stepAngle = 45f;
    public float rotationSpeed = 360f;
    public bool invertKeys = false;

    [Header("Outline")]
    public string hoverHexColor = "#FFFA67";
    public string selectedHexColor = "#FF0003";

    private static RotatableDial currentlySelectedDial;
    public static RotatableDial CurrentlySelectedDial => currentlySelectedDial;

    private Outline outline;
    private Color hoverColor;
    private Color selectedColor;

    private bool isHovered;
    private bool isSelected;

    private Quaternion _targetRotation;
    private Coroutine _rotateRoutine;

    private void Awake()
    {
        _targetRotation = rotationSpace == Space.Self ? transform.localRotation : transform.rotation;

        SetupOutline();

        if (!ColorUtility.TryParseHtmlString(hoverHexColor, out hoverColor))
            hoverColor = Color.yellow;

        if (!ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor))
            selectedColor = Color.red;
    }

    private void OnEnable()
    {
        _targetRotation = rotationSpace == Space.Self ? transform.localRotation : transform.rotation;
    }

    private void OnDisable()
    {
        isHovered = false;

        if (isSelected)
        {
            isSelected = false;
            if (currentlySelectedDial == this)
                currentlySelectedDial = null;
        }

        if (outline != null)
            outline.enabled = false;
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
        if (!canRotateDial)
            return;

        isHovered = true;

        if (!isSelected)
        {
            EnableHoverOutline();
        }
    }

    private void OnMouseExit()
    {
        isHovered = false;

        if (!isSelected)
        {
            DisableOutline();
        }
        else
        {
            // Si estaba seleccionado y salimos del hover, mantenemos el color de seleccionado
            EnableSelectedOutline();
        }
    }

    private void OnMouseDown()
    {
        if (!canRotateDial)
            return;

        SelectThisDial();

        _targetRotation = rotationSpace == Space.Self ? transform.localRotation : transform.rotation;
    }

    public void SelectThisDial()
    {
        RotatableDial previousDial = currentlySelectedDial;
        currentlySelectedDial = this;

        if (previousDial != null && previousDial != this)
        {
            previousDial.DeselectDial();
        }

        isSelected = true;
        EnableSelectedOutline();
        Debug.Log($"Dial seleccionado: {name}");
    }

    public void DeselectDial()
    {
        isSelected = false;

        if (currentlySelectedDial == this)
        {
            currentlySelectedDial = null;
        }

        // Si el mouse sigue encima del anterior, queda con outline de hover; si no, se apaga
        if (isHovered && canRotateDial)
        {
            EnableHoverOutline();
        }
        else
        {
            DisableOutline();
        }
    }

    public static void ClearSelection()
    {
        if (currentlySelectedDial != null)
        {
            currentlySelectedDial.DeselectDial();
        }
    }

    [SerializeField] AudioSource rotationSound;

    private void Update()
    {
        if (!canRotateDial || currentlySelectedDial != this)
            return;

        float direction = invertKeys ? -1f : 1f;

        if (Input.GetKeyDown(KeyCode.A))
        {
            RotateByStep(stepAngle * direction);
            if (rotationSound != null) rotationSound.Play();
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            RotateByStep(-stepAngle * direction);
            if (rotationSound != null) rotationSound.Play();
        }
    }

    public void RotateByStep(float deltaAngle)
    {
        Vector3 axis = GetAxisVector();

        if (rotationSpace == Space.Self)
        {
            _targetRotation = _targetRotation * Quaternion.AngleAxis(deltaAngle, axis);
        }
        else
        {
            _targetRotation = Quaternion.AngleAxis(deltaAngle, axis) * _targetRotation;
        }

        if (rotationSpeed <= 0f)
        {
            ApplyRotation(_targetRotation);
            return;
        }

        if (_rotateRoutine != null)
        {
            StopCoroutine(_rotateRoutine);
        }
        _rotateRoutine = StartCoroutine(RotateSmoothly());
    }

    private IEnumerator RotateSmoothly()
    {
        while (Quaternion.Angle(GetCurrentRotation(), _targetRotation) > 0.01f)
        {
            Quaternion nextRot = Quaternion.RotateTowards(
                GetCurrentRotation(),
                _targetRotation,
                rotationSpeed * Time.deltaTime
            );
            ApplyRotation(nextRot);
            yield return null;
        }

        ApplyRotation(_targetRotation);
        _rotateRoutine = null;
    }

    private Quaternion GetCurrentRotation()
    {
        return rotationSpace == Space.Self ? transform.localRotation : transform.rotation;
    }

    private void ApplyRotation(Quaternion rot)
    {
        if (rotationSpace == Space.Self)
            transform.localRotation = rot;
        else
            transform.rotation = rot;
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
