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
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public void DisableOutline()
    {
        outline.enabled = false;
        UIManager.Instance.ChangeCursorOnInteract(false);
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
