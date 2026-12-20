using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrackerManager : MonoBehaviour
{
    [Header("Curvas de este jeroglífico")]
    [SerializeField] private List<HieroglyphCurveTracker> curveTrackers = new List<HieroglyphCurveTracker>();
    public Action<TrackerManager> HieroglyphCompletedAction;
    [HideInInspector] public bool delayExitOnWin;

    [Header("Trail")]
    public FollowMouseClick trail;

    [Header("Interactors (1 o 2)")]
    [SerializeField] private List<PuzzleInteractor> interactors = new List<PuzzleInteractor>();
    private readonly List<BoxCollider> interactorColliders = new List<BoxCollider>();

    [Header("State")]
    public bool OnPuzzle { get; private set; }
    public bool HasWon { get; private set; }
    private bool isTransitioning;

    [Header("Flags")]
    public bool isTarget;
    public bool subFloor;

    [Header("Camera")]
    [SerializeField] private GameObject CM_PuzzleCamera;
    [SerializeField] private GameObject uiHieroglyph;
    public Transform PuzzleCameraTransform => CM_PuzzleCamera != null ? CM_PuzzleCamera.transform : null;

    [Header("Managers")]
    [SerializeField] private HieroglyficManager hieroglyficManager;
    [SerializeField] private LevelThreeHieroglyficsOnWin levelThreeOnWin;

    private void Awake()
    {
        foreach (var puzzleInteractor in interactors)
        {
            if (puzzleInteractor == null) continue;

            if (puzzleInteractor.TryGetComponent(out BoxCollider col))
                interactorColliders.Add(col);
        }
    }

    private void Start()
    {
        foreach (var puzzleInteractor in interactors)
        {
            if (puzzleInteractor != null)
                puzzleInteractor.PuzzleAction += OnPuzzleMethod;
        }

        if (hieroglyficManager != null)
            hieroglyficManager.OnWinAction += OnWinMethod;

        if (trail != null)
            trail.gameObject.SetActive(false);

        foreach (var curve in curveTrackers)
        {
            if (curve == null) continue;
            curve.OnCompleted += OnWinMethod;
            curve.enabled = false;
        }
    }

    private void OnDestroy()
    {
        foreach (var puzzleInteractor in interactors)
        {
            if (puzzleInteractor != null)
                puzzleInteractor.PuzzleAction -= OnPuzzleMethod;
        }

        if (hieroglyficManager != null)
            hieroglyficManager.OnWinAction -= OnWinMethod;

        foreach (var curve in curveTrackers)
        {
            if (curve != null)
                curve.OnCompleted -= OnWinMethod;
        }
    }

    private void OnWinMethod(HieroglyficManager manager)
    {
        SetInteractorsEnabled(false);
    }

    private void Update()
    {
        if (!OnPuzzle || isTransitioning) return;

        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Executor(false, null, false);
        }
    }

    public void TurnPuzzleCamera(bool state)
    {
        if (CM_PuzzleCamera != null)
            CM_PuzzleCamera.SetActive(state);
    }

    private void SetCurvesActive(bool state)
    {
        foreach (var curve in curveTrackers)
        {
            if (curve != null && !curve.IsCompleted)
                curve.enabled = state;
        }
    }

    private void SetInteractorsEnabled(bool state)
    {
        foreach (var col in interactorColliders)
        {
            if (col != null)
                col.enabled = state;
        }
    }

    private void DisableAllOutlines()
    {
        foreach (var puzzleInteractor in interactors)
        {
            if (puzzleInteractor != null)
                puzzleInteractor.DisableOutline();
        }
    }

    public void PreparePuzzleCameraForWinCinematic()
    {
        isTransitioning = true;
        SetCurvesActive(false);

        if (trail != null)
            trail.gameObject.SetActive(false);
        if (uiHieroglyph != null)
            uiHieroglyph.SetActive(false);

        OnPuzzle = false;
    }

    public void ExitToGameplayAfterCinematic()
    {
        StartCoroutine(ExitAfterCinematicCoroutine());
    }

    private IEnumerator ExitAfterCinematicCoroutine()
    {
        yield return new WaitForSeconds(GameManager.Instance.CameraTransitionTime);

        HandsManager.Instance.SetPose(HandPose.Gameplay, ArmTarget.Left);
        NewEventManager.TriggerFreeze(false);

        yield return new WaitForSeconds(.5f);

        NewEventManager.TriggerGameplay();
        isTransitioning = false;
    }

    private void Executor(bool enterPuzzle, PuzzleInteractor interactorArg, bool onWin)
    {
        if (isTransitioning) return;

        if (HasWon && enterPuzzle) return;

        if (enterPuzzle)
        {
            DisableAllOutlines();
            SetInteractorsEnabled(false);

            StartCoroutine(EnterPuzzleCoroutine());
        }
        else
        {
            StartCoroutine(ExitPuzzleCoroutine(onWin));
        }
    }

    private IEnumerator EnterPuzzleCoroutine()
    {
        isTransitioning = true;
        OnPuzzle = true;
        HandsManager.Instance.SetPose(HandPose.Puzzle, ArmTarget.Left);
        NewEventManager.TriggerFreeze(true);

        yield return new WaitForSeconds(.5f);

        TurnPuzzleCamera(true);

        yield return new WaitForSeconds(GameManager.Instance.CameraTransitionTime);

        NewEventManager.TriggerPuzzle();
        if (trail != null)
            trail.gameObject.SetActive(true);
        if (uiHieroglyph != null)
            uiHieroglyph.SetActive(true);

        SetCurvesActive(true);

        isTransitioning = false;
    }

    private IEnumerator ExitPuzzleCoroutine(bool hasWon)
    {
        isTransitioning = true;

        SetCurvesActive(false);

        if (trail != null)
            trail.gameObject.SetActive(false);
        if (uiHieroglyph != null)
            uiHieroglyph.SetActive(false);

        TurnPuzzleCamera(false);

        OnPuzzle = false;

        yield return new WaitForSeconds(GameManager.Instance.CameraTransitionTime);

        HandsManager.Instance.SetPose(HandPose.Gameplay, ArmTarget.Left);
        NewEventManager.TriggerFreeze(false);

        yield return new WaitForSeconds(.5f);

        if (!hasWon)
            SetInteractorsEnabled(true);

        NewEventManager.TriggerGameplay();

        isTransitioning = false;
    }

    private void OnPuzzleMethod(PuzzleInteractor interactorArg)
    {
        Executor(true, interactorArg, false);
    }

    public void OnWinMethod()
    {
        if (HasWon) return;

        if (curveTrackers.Count > 0 && curveTrackers.All(c => c.IsCompleted))
        {
            HasWon = true;

            HieroglyphCompletedAction?.Invoke(this);

            if (!delayExitOnWin)
            {
                Executor(false, null, true);
            }

            SetInteractorsEnabled(false);

            if (levelThreeOnWin != null)
                levelThreeOnWin.CheckToUpdateCounter();

            if (subFloor && isTarget && hieroglyficManager != null)
                hieroglyficManager.CheckToUpdateCounter();
        }
    }
}
