using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class OnScaleActions : MonoBehaviour, Interactor
{
    [SerializeField] Plate sidePlate;
    [SerializeField] ScaleManager manager;
    public Action<Plate, OnScaleActions> plateInteractAction;
    public Action<OnScaleActions> garbageInteractAction;

    public bool isScale;
    Outline outline;
    Color originalColor;
    private bool isFlashingRed;

    public bool isLast;
    [SerializeField] Animator anim;
    [SerializeField] AudioSource doorSound;

    private void Awake()
    {
        outline = GetComponent<Outline>();

        manager.onScaleActions.Add(this);
    }

    private void Start()
    {
        outline.enabled = false;
        originalColor = outline.OutlineColor;
    }

    public void Aiming()
    {
        EnableOutline();
    }

    public void DisableOutline()
    {
        if (isFlashingRed) return;

        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public IEnumerator CannotEnter()
    {
        isFlashingRed = true;
        AudioManager.Instance.PlaySound("uiInterface", 0.5f); // feedback de que no se puede
        outline.OutlineColor = Color.red;
        outline.enabled = true;
        UIManager.Instance.ChangeCursorOnInteract(true);

        yield return new WaitForSeconds(0.5f);

        outline.OutlineColor = originalColor;
        isFlashingRed = false;
        DisableOutline();
    }

    public void EnableOutline()
    {
        if (!isFlashingRed)
        {
            outline.OutlineColor = originalColor;
        }
        outline.enabled = true;
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void Interact()
    {
        if (isLast)
        {
            if (HandInventory.hasObjInHand)
            {
                doorSound.Play();
                anim.SetTrigger("Open");
                garbageInteractAction?.Invoke(this);
                return;
            }
            else
            {
                if (!isFlashingRed)
                {
                    StartCoroutine(CannotEnter());
                }
                return;
            }
        }

        if (isScale)
            plateInteractAction?.Invoke(sidePlate, this);
        else
            garbageInteractAction?.Invoke(this);
    }
}
