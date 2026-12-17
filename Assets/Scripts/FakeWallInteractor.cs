using UnityEngine;
using UnityEngine.Playables;

public class FakeWallInteractor : MonoBehaviour, Interactor
{
    [SerializeField] private PlayableDirector timelineDirector;

    private BoxCollider boxCollider;
    private bool HasDone;

    [SerializeField] Outline outline;

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider>();

        outline.enabled = false;
    }

    public void Interact()
    {
        if (HasDone) return;

        Mecanism();
    }

    private void Mecanism()
    {
        HasDone = true;
        NewEventManager.TriggerCinematic();
        DisableOutline();
        boxCollider.enabled = false;
        timelineDirector.Play();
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

    public void Aiming()
    {
        EnableOutline();

        UIManager.Instance.ChangeCursorOnInteract(true);
    }
}