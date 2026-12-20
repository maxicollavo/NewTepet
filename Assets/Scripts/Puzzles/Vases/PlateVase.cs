using UnityEngine;

public class PlateVase : MonoBehaviour
{
    public static PlateVase HeldVase { get; private set; }

    [Header("Identificación y Arena")]
    public int vaseIndex;          // 0, 1, 2, 3 o 4
    public int sandLevel = 0;      // 0 = vacía, 1-3 = niveles de arena
    public int maxSandLevel = 3;

    [Header("Hijos dentro de ESTE prefab")]
    [SerializeField] private GameObject[] sandVisuals;

    [HideInInspector] public PressurePlateSpawnManager currentPlate;
    [HideInInspector] public int spawnIndex = -1;

    private void Start()
    {
        UpdateSandVisuals();
    }

    private void OnDisable()
    {
        // Si esta vasija estaba puesta en una rejilla y se apagó (porque PickToInventory la pickeó)
        if (currentPlate != null)
        {
            currentPlate.ReleaseSpawn(spawnIndex);
            currentPlate = null;
            spawnIndex = -1;
        }

        // Si el jugador tiene una Vase marcada como pickeada, esta es la que acaba de agarrar
        if (PickedObjData.Instance != null && PickedObjData.Instance.WasPicked(ObjectsToPick.Vase))
        {
            HeldVase = this;
            SyncHandVisual();
        }
    }

    public bool TryFillSand()
    {
        if (sandLevel >= maxSandLevel) return false;

        sandLevel++;
        UpdateSandVisuals();
        SyncHandVisual();
        return true;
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

    public void ClearHeldReference()
    {
        if (HeldVase == this)
        {
            HeldVase = null;
        }
    }
}
