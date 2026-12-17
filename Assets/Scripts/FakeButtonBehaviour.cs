using UnityEngine;

public class FakeButtonBehaviour : MonoBehaviour, Interactor
{
    [SerializeField] TorchFireEffect torchFire;
    [SerializeField] GameObject fireLight;
    [SerializeField] BoxCollider dialCollider;

    Outline outline;
    BoxCollider coll;
    Animator anim;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        coll = GetComponent<BoxCollider>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        outline.enabled = false;
    }

    void EnableOutline()
    {
        outline.enabled = true;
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

    public void Interact()
    {
        DisableOutline();
        anim.SetTrigger("Interact");
        fireLight.SetActive(true);
        coll.enabled = false;
        torchFire.TurnOnFire();
        dialCollider.enabled = true;
    }
}
