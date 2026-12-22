using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("Hijos dentro de este prefab (3D)")]
    [SerializeField] private GameObject[] sandVisuals;
    [SerializeField] private GameObject lightGo;

    [Header("UI dentro de este prefab")]
    [Tooltip("Arrastra aquí el objeto Canvas hijo de este prefab")]
    [SerializeField] private GameObject uiContainer;
    [Tooltip("Imágenes UI en orden: [0 = Vacío, 1 = Nivel 1, 2 = Nivel 2, 3 = Nivel 3]")]
    [SerializeField] private Image[] uiLevelImages;

    [HideInInspector] public PressurePlateSpawnManager currentPlate;
    [HideInInspector] public int spawnIndex = -1;

    private int lastLoggedSecond = -1;
    private bool uiDetached;

    private void Awake()
    {
        if (!AllVases.Contains(this))
        {
            AllVases.Add(this);
        }

        DetachUIToRoot();
        HideOwnUI();
    }

    private void DetachUIToRoot()
    {
        if (uiDetached || uiContainer == null) return;

        if (uiContainer.transform.parent != null)
        {
            uiContainer.transform.SetParent(null, false);
        }

        uiDetached = true;
    }

    private void OnDestroy()
    {
        AllVases.Remove(this);

        if (uiContainer != null)
        {
            Destroy(uiContainer);
        }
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
            // Apaga permanentemente la luz de guía del jarrón al pickearlo por primera vez
            if (lightGo != null)
            {
                lightGo.SetActive(false);
            }

            if (HeldVase != null && HeldVase != this)
            {
                HeldVase.HideOwnUI();
            }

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
        float progress = drainDuration > 0f ? (sandTimer / drainDuration) : 0f;
        UpdateOwnUI(sandLevel, progress);
    }

    public void UpdateOwnUI(int currentSand, float normalizedDrainProgress)
    {
        if (uiContainer != null && !uiContainer.activeSelf)
        {
            uiContainer.SetActive(true);
        }

        if (uiLevelImages == null || uiLevelImages.Length == 0) return;

        float currentLevelAlpha = Mathf.Clamp01(1f - normalizedDrainProgress);

        for (int i = 0; i < uiLevelImages.Length; i++)
        {
            if (uiLevelImages[i] == null) continue;

            if (i == 0)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], 1f);
            }
            else if (i < currentSand)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], 1f);
            }
            else if (i == currentSand)
            {
                uiLevelImages[i].gameObject.SetActive(true);
                SetImageAlpha(uiLevelImages[i], currentLevelAlpha);
            }
            else
            {
                uiLevelImages[i].gameObject.SetActive(false);
            }
        }
    }

    public void HideOwnUI()
    {
        if (uiLevelImages != null)
        {
            for (int i = 0; i < uiLevelImages.Length; i++)
            {
                if (uiLevelImages[i] != null)
                {
                    uiLevelImages[i].gameObject.SetActive(false);
                }
            }
        }

        if (uiContainer != null && uiContainer.activeSelf)
        {
            uiContainer.SetActive(false);
        }
    }

    private void SetImageAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    public void ClearHeldReference()
    {
        if (HeldVase == this)
        {
            HeldVase = null;
            HideOwnUI();

            if (HandVaseVisual.Instance != null)
            {
                HandVaseVisual.Instance.HideAllHandVases();
            }
        }
    }
}
