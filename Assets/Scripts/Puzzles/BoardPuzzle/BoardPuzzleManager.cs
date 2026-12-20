using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class BoardPuzzleManager : MonoBehaviour
{
    [Header("Callbacks")]
    public Action<BoardPuzzleManager> OnWin;
    [HideInInspector] public bool delayBackToGameplayOnWin;

    [Header("Piece Movement")]
    public float moveSpeed;
    bool isMoving;

    [Header("Pieces")]
    public BoardPiece[] pieces;
    private BoardPiece selectedPiece;
    public GameObject handPiece;

    [Header("Waypoints")]
    private BoardWaypoint currentWp;
    private BoardWaypoint newWaypoint;
    [SerializeField] private BoardWaypoint[] targets;

    [Header("Buttons")]
    public BoardButton[] buttons;
    private BoardButton pressedButton;
    private Vector2 direction;
    [SerializeField] MovePieceASDW movePiece;

    [Header("Colliders")]
    [SerializeField] List<BoxCollider> colliders;
    private bool previousState;

    [Header("Settings")]
    [SerializeField] BoxCollider interactorCollider;
    [SerializeField] GameObject CM_PuzzleCamera;
    public bool OnPuzzle { get; private set; }
    private bool HasWon;
    private bool canInteract = false;
    private bool canGoBack;
    [HideInInspector] public bool pieceOnBoard;
    [SerializeField] bool pieceIsRequired;

    [SerializeField] ObjectsToPick requiredObj;
    public GameObject uiBoardPuzzle;
    private Dictionary<BoardPiece, BoardWaypoint> pieceTargetMap = new Dictionary<BoardPiece, BoardWaypoint>();

    [SerializeField] PuzzleInteractor interactor;
    [SerializeField] PuzzleDefiner definer;

    [SerializeField] Transform pieceInHand;
    [SerializeField] Transform piecePivot;

    private Color originalInteractorColor;
    private bool isFlashingCannotEnter;

    private void Start()
    {
        movePiece.OnButtonPressed += GetButtonPressed;
        foreach (var p in pieces)
        {
            p.OnPieceSelected += GetSelectedPiece;
        }

        foreach (var b in buttons)
        {
            b.OnButtonPressed += GetButtonPressed;
        }

        for (int i = 0; i < pieces.Length; i++)
        {
            pieceTargetMap[pieces[i]] = targets[i];
        }

        foreach (var c in colliders)
        {
            c.enabled = false;
        }

        if (interactor != null && interactor.outline != null)
        {
            originalInteractorColor = interactor.outline.OutlineColor;
        }
        else
        {
            originalInteractorColor = new Color(1f, 0.98f, 0.404f, 1f);
        }

        interactor.PuzzleAction += OnPuzzleMethod;
    }

    private void OnDestroy()
    {
        movePiece.OnButtonPressed -= GetButtonPressed;
        foreach (var p in pieces) p.OnPieceSelected -= GetSelectedPiece;
        foreach (var b in buttons) b.OnButtonPressed -= GetButtonPressed;
        interactor.PuzzleAction -= OnPuzzleMethod;
    }

    private void Update()
    {
        bool currentState = OnPuzzle;

        if (currentState != previousState)
        {
            SwitchColliders(currentState);
            previousState = currentState;
        }

        if (!canGoBack) return;

        if (currentState && Input.GetKeyDown(KeyCode.Mouse1))
        {
            BackToGameplay();
        }
    }

    void OnPuzzleMethod(PuzzleInteractor interactor)
    {
        EnterPuzzle();
    }

    public void EnterPuzzle()
    {
        if (HasWon) return;

        if (!pieceIsRequired)
        {
            StartCoroutine(EnterPuzzleCoroutine());
            return;
        }

        if (PickedObjData.Instance.WasPicked(requiredObj) || pieceOnBoard)
        {
            StartCoroutine(EnterPuzzleCoroutine());
            return;
        }

        if (!isFlashingCannotEnter)
        {
            StartCoroutine(CannotEnter(interactor));
        }
    }

    public IEnumerator EnterPuzzleCoroutine()
    {
        if (!pieceOnBoard && pieceInHand != null)
        {
            isFlashingCannotEnter = false;
            if (interactor != null && interactor.outline != null)
                interactor.outline.OutlineColor = originalInteractorColor;

            interactorCollider.enabled = false;
            ParabolaController.Instance.FollowParabolaTo(pieceInHand, piecePivot);
            yield return new WaitForSeconds(0.7f);
            pieceInHand.gameObject.SetActive(false);
            pieces[1].gameObject.SetActive(true);
            pieceOnBoard = true;
            yield return new WaitForSeconds(0.5f);
            interactorCollider.enabled = true;
        }
        else
        {
            RotateArmsToPuzzle();
            NewEventManager.TriggerFreeze(true);
            yield return new WaitForSeconds(0.5f);
            TurnPuzzleCamera(true);
            interactor.DisableOutline();
            interactorCollider.enabled = false;
            canGoBack = false;
            canInteract = false;
            yield return new WaitForSeconds(1.5f);
            canGoBack = true;
            canInteract = true;
            PickedObjData.Instance.MarkAsThrowed(requiredObj, false);
            NewEventManager.TriggerPuzzle();
            CanInteractWithPuzzle();
        }
    }

    public void RotateArmsToPuzzle()
    {
        HandsManager.Instance.SetPose(HandPose.Puzzle);
    }

    public void RotateArmsToGameplay()
    {
        HandsManager.Instance.SetPose(HandPose.Gameplay);
    }

    public void CanInteractWithPuzzle()
    {
        movePiece.enabled = true;
        OnPuzzle = true;
        if (uiBoardPuzzle != null)
            uiBoardPuzzle.SetActive(true);
    }

    public void ForceClosePuzzleCameraForCinematic()
    {
        if (selectedPiece != null)
        {
            selectedPiece.DeselectPiece();
            selectedPiece = null;
        }

        if (uiBoardPuzzle != null)
            uiBoardPuzzle.SetActive(false);

        movePiece.enabled = false;
        OnPuzzle = false;
        TurnPuzzleCamera(false);
    }

    public void BackToGameplay()
    {
        SetOnGameplay();
    }

    private void SetOnGameplay()
    {
        if (selectedPiece != null)
        {
            selectedPiece.DeselectPiece();
            selectedPiece = null;
        }

        if (uiBoardPuzzle != null)
            uiBoardPuzzle.SetActive(false);

        movePiece.enabled = false;
        OnPuzzle = false;
        TurnPuzzleCamera(OnPuzzle);
        NewEventManager.TriggerGameplay();
        StartCoroutine(ExitPuzzleCoroutine());
    }

    public IEnumerator ExitPuzzleCoroutine()
    {
        canGoBack = false;
        yield return new WaitForSeconds(1.5f);
        RotateArmsToGameplay();
        NewEventManager.TriggerFreeze(false);
        canGoBack = true;

        if (!HasWon)
            interactorCollider.enabled = true;
    }

    private void TurnPuzzleCamera(bool state)
    {
        if (state)
        {
            CM_PuzzleCamera.SetActive(true);
        }
        else
        {
            CM_PuzzleCamera.SetActive(false);
        }
    }

    void SwitchColliders(bool state)
    {
        foreach (var c in colliders)
        {
            c.enabled = state;
        }
    }

    void GetButtonPressed(Vector2 pressedDirection, IButtonInput button)
    {
        if (!canInteract || isMoving) return;

        isMoving = true;
        direction = pressedDirection;

        if (selectedPiece == null || currentWp == null)
        {
            isMoving = false;
            return;
        }

        if (currentWp.neighbors.TryGetValue(direction, out BoardWaypoint nextWp) && !nextWp.IsUsing)
        {
            newWaypoint = nextWp;
            StartCoroutine(MoveToTarget(selectedPiece, newWaypoint.transform.position, currentWp, nextWp, button));
        }
        else
        {
            StartCoroutine(CannotMove(button));
        }
    }

    void GetSelectedPiece(BoardPiece piece)
    {
        if (selectedPiece != null)
        {
            selectedPiece.DeselectPiece();
            selectedPiece = null;
        }

        selectedPiece = piece;
        currentWp = piece.currentWp;
    }

    private IEnumerator MoveToTarget(BoardPiece piece, Vector3 targetPos, BoardWaypoint currentW, BoardWaypoint nextW, IButtonInput button)
    {
        if (button is IOutlineButton ob)
        {
            ob.EnableOutline();
        }

        SetPiecesTrigger(false);
        AudioManager.Instance.PlaySound("MoveStone2");

        while (Vector3.Distance(piece.transform.position, targetPos) > 0.01f)
        {
            piece.transform.position = Vector3.MoveTowards(piece.transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        piece.transform.position = targetPos;
        yield return new WaitForSeconds(0.2f);

        currentW.IsUsing = false;
        nextW.IsUsing = true;
        piece.currentWp = nextW;
        currentWp = nextW;
        isMoving = false;
        SetPiecesTrigger(true);

        if (button is IOutlineButton obEnd)
        {
            obEnd.DisableOutline();
        }

        CheckPosition(piece, nextW);
    }

    private void SetPiecesTrigger(bool state)
    {
        foreach (BoardPiece piece in pieces)
        {
            piece.coll.enabled = state;
        }
    }

    private IEnumerator CannotMove(IButtonInput button)
    {
        if (button is IOutlineButton ob)
        {
            ob.EnableOutline();
            var originalColor = ob.outline.OutlineColor;
            ob.outline.OutlineColor = Color.red;
            yield return new WaitForSeconds(0.5f);
            ob.outline.OutlineColor = originalColor;
            ob.DisableOutline();
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        isMoving = false;
    }

    private IEnumerator CannotEnter(PuzzleInteractor button)
    {
        isFlashingCannotEnter = true;
        button.EnableOutline();
        button.outline.OutlineColor = Color.red;

        yield return new WaitForSeconds(0.5f);

        button.outline.OutlineColor = originalInteractorColor;
        button.DisableOutline();
        isFlashingCannotEnter = false;
        isMoving = false;
    }

    private void CheckPosition(BoardPiece piece, BoardWaypoint wp)
    {
        if (!pieceTargetMap.ContainsKey(piece)) return;

        var targetWp = pieceTargetMap[piece];

        if (wp == targetWp)
        {
            piece.OnPositionWinner = true;
        }
        else
        {
            piece.OnPositionWinner = false;
        }

        CheckWin();
    }

    private void CheckWin()
    {
        foreach (var piece in pieces)
        {
            if (!piece.OnPositionWinner) return;
        }

        Win();
    }

    void Win()
    {
        HasWon = true;
        foreach (var piece in pieces) piece.DisableOutline();

        if (delayBackToGameplayOnWin)
        {
            canInteract = false;
            canGoBack = false;
            movePiece.enabled = false;
            if (uiBoardPuzzle != null) uiBoardPuzzle.SetActive(false);

            OnWin?.Invoke(this);
        }
        else
        {
            BackToGameplay();
            OnWin?.Invoke(this);
        }
    }
}