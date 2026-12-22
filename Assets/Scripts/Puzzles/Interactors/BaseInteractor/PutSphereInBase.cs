using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class PutSphereInBase : MonoBehaviour, Interactor
{
    Outline outline;
    BoxCollider coll;

    [SerializeField] ObjectsToPick requiredObj;

    [SerializeField] private Transform sphereInHand;
    [SerializeField] private Transform spherePivot;

    private Color originalColor;
    private bool isFlashingRed;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        coll = GetComponent<BoxCollider>();
        originalColor = outline.OutlineColor;
    }

    private void Start()
    {
        outline.enabled = false;
    }

    public void DisableOutline()
    {
        if (isFlashingRed) return;

        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    void EnableOutline()
    {
        if (!isFlashingRed)
        {
            outline.OutlineColor = originalColor;
        }
        outline.enabled = true;
    }

    public void Aiming()
    {
        EnableOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void Interact()
    {
        if (PickedObjData.Instance.WasPicked(requiredObj))
        {
            StartCoroutine(EnterPuzzleCoroutine());
        }
        else if (!isFlashingRed)
        {
            StartCoroutine(CannotPick());
        }
    }

    [SerializeField] RotateSphere sphere;

    public IEnumerator EnterPuzzleCoroutine()
    {
        ParabolaController.Instance.FollowParabolaTo(sphereInHand, spherePivot);
        PickedObjData.Instance.MarkAsThrowed(requiredObj, false);
        coll.enabled = false;
        isFlashingRed = false;
        DisableOutline();

        yield return new WaitForSeconds(0.5f);

        sphere.gameObject.SetActive(true);
        AudioManager.Instance.PlaySound("EsferaEncaja", 0.9f);
        sphereInHand.gameObject.SetActive(false);

        HandInventory.hasObjInHand = false;
    }


    private IEnumerator CannotPick()
    {
        isFlashingRed = true;
        AudioManager.Instance.PlaySound("NoSePuede", 0.5f);
        outline.OutlineColor = Color.red;
        outline.enabled = true;

        yield return new WaitForSeconds(0.5f);

        outline.OutlineColor = originalColor;
        isFlashingRed = false;
        DisableOutline();
    }
}
