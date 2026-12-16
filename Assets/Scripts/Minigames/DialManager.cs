using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialManager : MonoBehaviour
{
    [SerializeField] CheckAlignmentsDial checkAlignments;
    [SerializeField] EnterDial enterDial;

    [SerializeField] private PuzzleInteractor interactor;
    [SerializeField] private BoxCollider interactorCollider;

    [SerializeField] List<GameObject> _dialElements;

    public Action OnSpaceAction;
    public static DialManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        enterDial.EnterDialAction += EnterDialMethod;
        checkAlignments.OnDialAligned += OnWinMethod;

        _rotatableDialArray = checkAlignments.GetDials();
    }

    private void Update()
    {
        if (!_canGoBack || hasWon) return;

        if (Input.GetKeyDown(KeyCode.Mouse1) && _onPuzzle)
        {
            ExitDialMethod();
        }

        if (Input.GetKeyDown(KeyCode.Space) && _onPuzzle)
        {
            OnSpaceAction?.Invoke();
        }
    }

    #region States
    RotatableDial[] _rotatableDialArray;
    private bool _onPuzzle;
    private bool _canGoBack;
    private bool hasWon;
    [SerializeField] private GameObject _buttonGo;

    private void RotatableDialState(bool state)
    {
        foreach (var d in _rotatableDialArray)
        {
            if (d == null) continue;
            d.canRotateDial = state;
            if (!state)
                d.DisableOutline();
        }

        if (!state)
        {
            RotatableDial.ClearSelection();
        }
    }

    private void GameplayStates(bool state)
    {
        _onPuzzle = state;
        _canGoBack = state;
    }
    #endregion

    #region Cameras
    [SerializeField] GameObject _dialCamera;

    public void TurnDialCamera(bool state)
    {
        _dialCamera.SetActive(state);
    }
    #endregion

    #region Enter and Exit
    private Coroutine _executeRoutine;
    private bool _isTransitioning;

    private void SetInteractors(bool state)
    {
        interactorCollider.enabled = state;
    }

    private void DisableInteractorOutline()
    {
        interactor.DisableOutline();
    }

    private void EnterDialMethod()
    {
        if (hasWon) return;
        Execute(true, NewEventManager.TriggerPuzzle);
    }

    private void ExitDialMethod()
    {
        RotatableDial.ClearSelection();
        Execute(false, NewEventManager.TriggerGameplay);
    }

    private void Execute(bool state, Action triggerEvent)
    {
        if (state == _onPuzzle) return;

        if (_isTransitioning) return;

        _executeRoutine = StartCoroutine(ExecuteCoroutine(state, triggerEvent));
    }

    private IEnumerator ExecuteCoroutine(bool state, Action triggerEvent)
    {
        _isTransitioning = true;

        if (state)
        {
            NewEventManager.TriggerFreeze(true);
            HandsManager.Instance.SetPose(HandPose.Puzzle, ArmTarget.Both);

            GameplayStates(true);

            yield return new WaitForSeconds(0.5f);
        }
        else
        {
            // Apagamos la entrada al puzzle apenas empieza a salir
            if (enterDialColl != null)
                enterDialColl.enabled = false;
        }

        TurnDialCamera(state);
        RotatableDialState(state);
        TurnUI(state);
        SetDialColliders(state);
        DisableInteractorOutline();

        if (!state)
        {
            yield return new WaitForSeconds(GameManager.Instance.CameraTransitionTime);
            HandsManager.Instance.SetPose(HandPose.Gameplay, ArmTarget.Both);
            NewEventManager.TriggerFreeze(false);

            GameplayStates(false);

            // Recién acá terminó de volver la cámara al jugador
            if (!hasWon && enterDialColl != null)
                enterDialColl.enabled = true;
        }

        triggerEvent?.Invoke();

        _isTransitioning = false;
        _executeRoutine = null;
    }

    private void TurnUI(bool state)
    {
        foreach (var e in _dialElements)
        {
            e.SetActive(state);
        }
    }

    [SerializeField] MeshCollider[] dialColl;
    [SerializeField] BoxCollider enterDialColl;

    private void SetDialColliders(bool state)
    {
        foreach (var c in dialColl)
        {
            if (c != null)
                c.enabled = state;
        }

        if (state && enterDialColl != null)
            enterDialColl.enabled = false;
    }

    #endregion

    #region OnWin
    [SerializeField] Animator _doorAnim;
    [SerializeField] AudioSource _doorSound;
    private void OnWinMethod()
    {
        Reward();
    }

    private void Reward()
    {
        hasWon = true;
        RotatableDial.ClearSelection();
        ExitDialMethod();
        if (_buttonGo != null && _buttonGo.TryGetComponent(out BoxCollider btnCol))
            btnCol.enabled = false;
        StartCoroutine(RewardCoroutine());
    }

    private IEnumerator RewardCoroutine()
    {
        yield return new WaitForSeconds(1.5f);
        _doorAnim.SetTrigger("Open");
        NewEventManager.TriggerDoorOpen();
        _doorSound.Play();
        _buttonGo.GetComponent<Animator>().SetTrigger("Interact");
    }
    #endregion
}
