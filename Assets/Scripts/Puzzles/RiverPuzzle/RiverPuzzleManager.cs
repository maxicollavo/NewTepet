using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RiverPuzzleManager : MonoBehaviour
{
    [Header("Callbacks")]
    public Action OnWin;

    [Header("Piece Movement")]
    public float moveSpeed;
    bool isMoving;

    [Header("Pieces")]
    public RiverPiece[] pieces;
    private RiverPiece selectedPiece;

    [Header("Waypoints")]
    private RiverWaypoint currentWp;
    private RiverWaypoint newWaypoint;
    [SerializeField] private RiverWaypoint[] targets;

    [Header("Movement Inputs")]
    private Vector2 direction;
    [SerializeField] MovePieceASDW movePiece;

    [Header("Colliders")]
    List<BoxCollider> colliders = new List<BoxCollider>();
    private bool previousState;
    [SerializeField] BoxCollider tableColl;
    [SerializeField] BoxCollider wallColl;

    [Header("Settings")]
    [SerializeField] GameObject CM_PuzzleCamera;
    public bool OnPuzzle { get; private set; }
    private bool HasWon;
    [HideInInspector] public bool canInteract;
    public bool canEnterTable;
    private bool canGoBack;
    private bool isTransitioning;
    public GameObject uiRiverPuzzle;
    private Dictionary<RiverPiece, RiverWaypoint> pieceTargetMap = new Dictionary<RiverPiece, RiverWaypoint>();
    [SerializeField] GameObject interactorGO;
    BoxCollider interactorCollider;
    PuzzleInteractor interactor;
    PuzzleDefiner definer;

    private Color originalInteractorColor;
    private bool isFlashingCannotEnter;

    private void Awake()
    {
        foreach (var piece in pieces)
        {
            if (piece == null) continue;

            // Solo agregamos el collider si la pieza realmente tiene uno (ignora la pieza fija)
            if (piece.TryGetComponent(out BoxCollider boxColl))
            {
                colliders.Add(boxColl);
            }
        }

        interactorCollider = interactorGO.GetComponent<BoxCollider>();
        interactor = interactorGO.GetComponent<PuzzleInteractor>();
        definer = CM_PuzzleCamera.GetComponent<PuzzleDefiner>();
    }

    private void Start()
    {
        movePiece.OnButtonPressed += GetButtonPressed;

        foreach (var p in pieces)
        {
            if (p != null && !p.isFixed)
                p.OnPieceSelected += GetSelectedPiece;
        }

        // Aseguramos no pasarnos del largo de ninguno de los dos arrays
        int count = Mathf.Min(pieces.Length, targets.Length);
        for (int i = 0; i < count; i++)
        {
            if (pieces[i] != null && targets[i] != null)
            {
                pieceTargetMap[pieces[i]] = targets[i];
            }
        }

        foreach (var c in colliders)
        {
            if (c != null)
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
        foreach (var p in pieces)
        {
            if (p != null && !p.isFixed)
                p.OnPieceSelected -= GetSelectedPiece;
        }

        if (interactor != null)
            interactor.PuzzleAction -= OnPuzzleMethod;

        if (movePiece != null)
            movePiece.OnButtonPressed -= GetButtonPressed;
    }

    private void Update()
    {
        bool currentState = OnPuzzle;

        if (currentState != previousState)
        {
            SwitchColliders(currentState);
            previousState = currentState;
        }

        if (!canGoBack || isTransitioning) return;

        if (currentState && Input.GetKeyDown(KeyCode.Mouse1))
        {
            BackToGameplay();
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

        if (currentWp.neighbors.TryGetValue(direction, out RiverWaypoint nextWp) && !nextWp.IsUsing)
        {
            newWaypoint = nextWp;
            StartCoroutine(MoveToTarget(selectedPiece, newWaypoint.transform.position, currentWp, nextWp, button));
        }
        else
        {
            StartCoroutine(CannotMove(button));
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

    void OnPuzzleMethod(PuzzleInteractor interactor)
    {
        if (!canEnterTable)
        {
            if (!isFlashingCannotEnter)
            {
                StartCoroutine(CannotEnter(interactor));
            }
            return;
        }

        EnterPuzzle();
    }

    public void EnterPuzzle()
    {
        if (HasWon || OnPuzzle || isTransitioning) return;

        StartCoroutine(EnterPuzzleCoroutine());
    }

    public IEnumerator EnterPuzzleCoroutine()
    {
        isTransitioning = true;
        isFlashingCannotEnter = false;
        if (interactor != null && interactor.outline != null)
            interactor.outline.OutlineColor = originalInteractorColor;

        interactor.DisableOutline();
        interactorCollider.enabled = false;
        canGoBack = false;
        canInteract = false;

        NewEventManager.TriggerFreeze(true);
        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Puzzle);
        HandsManager.Instance.LockPose = true;
        yield return new WaitForSeconds(0.5f);

        TurnPuzzleCamera(true);
        yield return new WaitForSeconds(1.5f);

        canGoBack = true;
        canInteract = true;
        isTransitioning = false;
        NewEventManager.TriggerPuzzle();
        CanInteractWithPuzzle();
    }

    public void CanInteractWithPuzzle()
    {
        movePiece.enabled = true;
        OnPuzzle = true;
        if (uiRiverPuzzle != null)
            uiRiverPuzzle.SetActive(true);
    }

    public void BackToGameplay()
    {
        if (isTransitioning) return;
        SetOnGameplay();
    }

    private void SetOnGameplay()
    {
        if (selectedPiece != null)
        {
            selectedPiece.DeselectPiece();
            selectedPiece = null;
        }

        if (uiRiverPuzzle != null)
            uiRiverPuzzle.SetActive(false);

        movePiece.enabled = false;
        OnPuzzle = false;
        TurnPuzzleCamera(false);
        StartCoroutine(ExitPuzzleCoroutine());
    }

    public IEnumerator ExitPuzzleCoroutine()
    {
        isTransitioning = true;
        canGoBack = false;
        canInteract = false;

        yield return new WaitForSeconds(1.5f);

        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Gameplay);
        yield return new WaitForSeconds(0.5f);

        NewEventManager.TriggerFreeze(false);
        NewEventManager.TriggerGameplay();

        canGoBack = true;
        isTransitioning = false;
        interactorCollider.enabled = !HasWon;
    }

    private void TurnPuzzleCamera(bool state)
    {
        CM_PuzzleCamera.SetActive(state);
    }

    void SwitchColliders(bool state)
    {
        foreach (var c in colliders)
        {
            if (c != null)
                c.enabled = state;
        }
    }

    void GetSelectedPiece(RiverPiece piece)
    {
        if (piece.isFixed) return;

        if (selectedPiece != null)
        {
            selectedPiece.DeselectPiece();
            selectedPiece = null;
        }

        selectedPiece = piece;
        currentWp = piece.currentWp;
    }

    private IEnumerator MoveToTarget(RiverPiece piece, Vector3 targetPos, RiverWaypoint currentW, RiverWaypoint nextW, IButtonInput button)
    {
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
        foreach (RiverPiece piece in pieces)
        {
            // Protegemos con null-check porque la pieza fija no tiene BoxCollider
            if (piece != null && piece.coll != null)
            {
                piece.coll.enabled = state;
            }
        }
    }

    private void CheckPosition(RiverPiece piece, RiverWaypoint wp)
    {
        if (!pieceTargetMap.ContainsKey(piece)) return;

        var targetWp = pieceTargetMap[piece];

        if (wp == targetWp)
        {
            piece.OnPositionWinner = true;
            if (piece.bloom != null) piece.bloom.ActiveBloom();
        }
        else
        {
            piece.OnPositionWinner = false;
            if (piece.bloom != null) piece.bloom.DesactiveBloom();
        }

        CheckWin();
    }

    private void CheckWin()
    {
        foreach (var piece in pieces)
        {
            if (piece != null && !piece.OnPositionWinner) return;
        }

        Win();
    }

    void Win()
    {
        HasWon = true;
        BackToGameplay();
        OnWin?.Invoke();
        foreach (var piece in pieces)
        {
            if (piece != null)
                piece.DisableOutline();
        }

        if (wallColl != null)
            wallColl.enabled = true;
    }

    private IEnumerator CannotEnter(PuzzleInteractor interactor)
    {
        isFlashingCannotEnter = true;
        AudioManager.Instance.PlaySound("uiInterface", 0.5f);
        interactor.EnableOutline();
        interactor.outline.OutlineColor = Color.red;

        yield return new WaitForSeconds(0.5f);

        interactor.outline.OutlineColor = originalInteractorColor;
        interactor.DisableOutline();
        isFlashingCannotEnter = false;
    }
}
