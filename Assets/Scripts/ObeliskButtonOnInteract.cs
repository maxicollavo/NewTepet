using UnityEngine;

public class ObeliskButtonOnInteract : MonoBehaviour, Interactor
{
    [SerializeField] private Animator doorAnim;
    private BoxCollider coll;
    private Outline outline;

    private void Awake()
    {
        coll = GetComponent<BoxCollider>();
        outline = GetComponent<Outline>();
    }

    private void Start()
    {
        outline.enabled = false;
    }

    public void Aiming()
    {
        EnableOutline();
    }

    public void DisableOutline()
    {
        outline.enabled = false;
    }

    void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Interact()
    {
        doorAnim.SetTrigger("Open");
        AudioManager.Instance.PlaySound("rocaMoviendose");
        coll.enabled = false;
    }
}
