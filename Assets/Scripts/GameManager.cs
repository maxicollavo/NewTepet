using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("States Manager")]
    [HideInInspector] public PowerStates state;

    [Header("Pause Manager")]
    [SerializeField] GameObject pauseMenu;
    private bool pauseTriggered;

    [Header("Gameplay")]
    public List<GameObject> TPWaypoints;
    public FPSController FPController;
    public GameObject hand;
    public GameObject crosshair;
    public CameraManager camManager;
    public CinemachineCamera playerCam;
    public bool canCheck;
    private bool requiresHand;
    [SerializeField] GameObject playerObj;
    [SerializeField] Transform playerSpawner;
    [SerializeField] float cameraTransitionTime;
    public float CameraTransitionTime => cameraTransitionTime;

    [HideInInspector] public int roomCounter;

    public bool HasPiece;

    [SerializeField] PyramidAnimations pyramidAnimations;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        NewEventManager.OnPaused += ApplyPauseState;
    }

    private void OnDisable()
    {
        NewEventManager.OnPaused -= ApplyPauseState;
    }

    private void Start()
    {
        SpawnPlayer();

        CinemachineCore.BlendCreatedEvent.AddListener(OnBlendCreated);
        CinemachineCore.BlendFinishedEvent.AddListener(OnBlendFinished);

        NewEventManager.TriggerGameplay();

        Time.timeScale = 1;
    }

    private void OnDestroy()
    {
        CinemachineCore.BlendCreatedEvent.RemoveListener(OnBlendCreated);
        CinemachineCore.BlendFinishedEvent.RemoveListener(OnBlendFinished);
    }

    private void OnBlendCreated(CinemachineCore.BlendEventParams evtParams)
    {
        var camA = evtParams.Blend.CamA as CinemachineCamera;
        var camB = evtParams.Blend.CamB as CinemachineCamera;

        bool isPlayerCamA = evtParams.Blend.CamA == playerCam as ICinemachineCamera;
        bool isPlayerCamB = evtParams.Blend.CamB == playerCam as ICinemachineCamera;

        if (!isPlayerCamA && !isPlayerCamB)
            return;

        CinemachineCamera otherCamera = isPlayerCamA ? camB : camA;

        if (otherCamera == null)
            return;

        PuzzleDefiner definer = otherCamera.GetComponent<PuzzleDefiner>();

        if (definer == null)
            return;

        AudioManager.Instance.PlaySound("CameraTransition", 0.2f);

        requiresHand = definer.requiresHand;
        OnPuzzleMethod(requiresHand);
    }

    private void OnBlendFinished(ICinemachineMixer cam1, ICinemachineCamera cam2)
    {
        if (cam2 == playerCam as ICinemachineCamera)
        {
            OnGameplayMethod();
        }
    }

    [SerializeField] PlayableDirector playableDirector;
    [SerializeField] GameObject blinkCanvas;
    [SerializeField] CinemachineCamera cinemachine;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseTrigger();
        }

        if (Input.GetKeyDown(KeyCode.F1))
        {
            SceneManager.LoadScene("Level_One");
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            SceneManager.LoadScene("Level_Two");
        }

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            playableDirector.Stop();
            cinemachine.Priority = 9;
            blinkCanvas.SetActive(false);
            StartGame();
        }
    }

    public void StartGame()
    {
        FPController.EnableInputs();
    }

    private void SpawnPlayer()
    {
        playerObj.transform.position = playerSpawner.position;
        playerObj.transform.rotation = playerSpawner.rotation;
    }

    private void PauseTrigger()
    {
        pauseTriggered = !pauseTriggered;

        if (pauseMenu != null)
            pauseMenu.SetActive(pauseTriggered);

        NewEventManager.TriggerPause(pauseTriggered);
    }

    private void ApplyPauseState(bool isPaused)
    {
        pauseTriggered = isPaused;

        if (PlayerInputHandler.Instance != null)
            PlayerInputHandler.Instance.EnableLook(!isPaused);

        if (isPaused)
        {
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnPuzzleMethod(bool requiresHand)
    {
        SetGameplayElementsActive(active: false, requiresHand: requiresHand, playInteractAnim: false);
        FPController.enabled = false;
    }

    void OnGameplayMethod()
    {
        SetGameplayElementsActive(active: true, requiresHand: true, playInteractAnim: true);
        FPController.enabled = true;
        NewEventManager.TriggerGameplay();
    }

    private void SetGameplayElementsActive(bool active, bool requiresHand, bool playInteractAnim)
    {
        crosshair.SetActive(active);
        hand.SetActive(requiresHand);

        if (playInteractAnim && requiresHand && pyramidAnimations != null)
        {
            pyramidAnimations.PlayInteractAnimation();
        }
    }
}

public enum PowerStates
{
    OnLaser,
    OnDimension
}

public enum RailColors
{
    Red,
    Blue,
    Yellow,
    Green
}
