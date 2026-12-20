using System.Collections.Generic;
using UnityEngine;

public class PlateVase : MonoBehaviour
{
    public static PlateVase HeldVase { get; private set; }
    public static readonly List<PlateVase> AllVases = new List<PlateVase>();

    [Header("Identificación y Arena")]
    public int vaseIndex;
    public int sandLevel = 0;
    public int maxSandLevel = 3;

    [Header("Temporizador de Vaciado (Visible en Play)")]
    public float drainDuration = 30f;
    public float sandTimer = 0f;
    [SerializeField] private bool showDebugLogs = true;

    [Header("Hijos dentro de este prefab")]
    [SerializeField] private GameObject[] sandVisuals;

    [HideInInspector] public PressurePlateSpawnManager currentPlate;
    [HideInInspector] public int spawnIndex = -1;

    private int lastLoggedSecond = -1;

    private void Awake()
    {
        if (!AllVases.Contains(this))
        {
            AllVases.Add(this);
        }
    }

    private void OnDestroy()
    {
        AllVases.Remove(this);
    }

    private void Start()
    {
        UpdateSandVisuals();
    }

    private void OnDisable()
    {
        if (currentPlate != null)
        {
            currentPlate.ReleaseSpawn(spawnIndex);
            currentPlate = null;
            spawnIndex = -1;
        }

        if (PickedObjData.Instance != null && PickedObjData.Instance.WasPicked(ObjectsToPick.Vase))
        {
            HeldVase = this;
            SyncHandVisual();
            SyncHandUI();
        }
    }

    public bool TryFillSand()
    {
        if (sandLevel >= maxSandLevel) return false;

        sandLevel++;
        sandTimer = 0f;
        lastLoggedSecond = -1;

        UpdateSandVisuals();
        SyncHandVisual();
        SyncHandUI();
        return true;
    }

    public void TickSandDrain(float deltaTime)
    {
        if (sandLevel <= 0)
        {
            sandTimer = 0f;
            lastLoggedSecond = -1;
            return;
        }

        bool isHeld = (HeldVase == this);
        bool isOnPlate = (currentPlate != null && gameObject.activeInHierarchy);

        if (!isHeld && !isOnPlate)
        {
            return;
        }

        if (isOnPlate && currentPlate.isConfirmed)
        {
            sandTimer = 0f;
            lastLoggedSecond = -1;
            return;
        }

        sandTimer += deltaTime;

        if (isHeld)
        {
            SyncHandUI();
        }

        if (showDebugLogs)
        {
            int currentSec = Mathf.FloorToInt(sandTimer);
            if (currentSec != lastLoggedSecond)
            {
                lastLoggedSecond = currentSec;
                string estado = isHeld ? "EN MANO" : $"EN BASE ({currentPlate.name})";
            }
        }

        if (sandTimer >= drainDuration)
        {
            sandTimer -= drainDuration;
            lastLoggedSecond = -1;
            sandLevel--;

            UpdateSandVisuals();

            if (isHeld)
            {
                SyncHandVisual();
                SyncHandUI();
            }

            if (isOnPlate)
            {
                currentPlate.OnVaseSandChanged();
            }
        }
    }

    public void UpdateSandVisuals()
    {
        if (sandVisuals == null || sandVisuals.Length == 0) return;

        for (int i = 0; i < sandVisuals.Length; i++)
        {
            if (sandVisuals[i] != null)
            {
                sandVisuals[i].SetActive(i == sandLevel - 1);
            }
        }
    }

    private void SyncHandVisual()
    {
        if (HandVaseVisual.Instance != null)
        {
            HandVaseVisual.Instance.UpdateHandVase(vaseIndex, sandLevel);
        }
    }

    private void SyncHandUI()
    {
        if (HandVaseUIVisual.Instance != null)
        {
            float progress = drainDuration > 0f ? (sandTimer / drainDuration) : 0f;
            HandVaseUIVisual.Instance.UpdateVaseUI(sandLevel, progress);
        }
    }

    public void ClearHeldReference()
    {
        if (HeldVase == this)
        {
            HeldVase = null;

            if (HandVaseVisual.Instance != null)
            {
                HandVaseVisual.Instance.HideAllHandVases();
            }

            if (HandVaseUIVisual.Instance != null)
            {
                HandVaseUIVisual.Instance.HideUI();
            }
        }
    }
}
