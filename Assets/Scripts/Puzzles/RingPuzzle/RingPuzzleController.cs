using System.Collections;
using UnityEngine;

public class RingPuzzleController : MonoBehaviour, Interactor
{
    Outline outline;
    BoxCollider coll;
    bool onPuzzle;
    bool isTransitioning;

    [SerializeField] GameObject puzzleCam;
    [SerializeField] GameObject uiRingPuzzle;

    private void Update()
    {
        if (!onPuzzle || isTransitioning) return;

        if (Input.GetMouseButtonDown(1))
        {
            StartCoroutine(ExitPuzzle());
        }
    }

    private void Start()
    {
        outline = GetComponent<Outline>();
        coll = GetComponent<BoxCollider>();
        outline.enabled = false;
    }

    public void Interact()
    {
        if (onPuzzle || isTransitioning) return;

        StartCoroutine(EnterPuzzle());
    }

    public void DisableOutline()
    {
        outline.enabled = false;

        UIManager.Instance.ChangeCursorOnInteract(false);
    }

    public void EnableOutline()
    {
        outline.enabled = true;
    }

    public void Aiming()
    {
        if (onPuzzle || isTransitioning) return;

        EnableOutline();
        UIManager.Instance.ChangeCursorOnInteract(true);
    }

    public IEnumerator EnterPuzzle()
    {
        if (isTransitioning || onPuzzle) yield break;

        isTransitioning = true;
        DisableOutline();
        coll.enabled = false;
        onPuzzle = true;
        RingPuzzleManager.Instance.canInteract = false;

        NewEventManager.TriggerFreeze(true);
        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Puzzle);
        HandsManager.Instance.LockPose = true;
        yield return new WaitForSeconds(0.5f);

        puzzleCam.SetActive(true);
        yield return new WaitForSeconds(1.5f);

        RingPuzzleManager.Instance.canInteract = true;
        if (uiRingPuzzle != null) uiRingPuzzle.SetActive(true);
        NewEventManager.TriggerPuzzle();
        isTransitioning = false;
    }

    public IEnumerator ExitPuzzle(bool enableCollider = true)
    {
        if (isTransitioning || !onPuzzle) yield break;

        isTransitioning = true;
        RingPuzzleManager.Instance.DeselectAll();
        if (uiRingPuzzle != null) uiRingPuzzle.SetActive(false);
        puzzleCam.SetActive(false);
        RingPuzzleManager.Instance.canInteract = false;

        yield return new WaitForSeconds(1.5f);

        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Gameplay);
        yield return new WaitForSeconds(0.5f);

        coll.enabled = enableCollider;
        onPuzzle = false;
        isTransitioning = false;

        NewEventManager.TriggerFreeze(false);
        NewEventManager.TriggerGameplay();
    }
}
