using UnityEngine;

public class PressurePlateSpawnManager : MonoBehaviour
{
    [Header("Puntos de Spawn (4 por rejilla)")]
    [SerializeField] private Transform[] spawns;

    [Header("Objetivo de esta rejilla")]
    [SerializeField] private int targetSandLevel; // Ej: 1, 2, 3, 4 o 5

    [HideInInspector] public int usedSpawns { get; private set; }

    private GameObject[] occupiedSpawns;

    private void Awake()
    {
        occupiedSpawns = new GameObject[spawns.Length];
    }

    public bool TrySpawnVase(PlateVase heldVase)
    {
        if (heldVase == null) return false;

        for (int i = 0; i < spawns.Length; i++)
        {
            if (occupiedSpawns[i] == null)
            {
                // 1. Ocupamos el slot y subimos usedSpawns
                occupiedSpawns[i] = heldVase.gameObject;
                usedSpawns++;

                // 2. Asignamos la referencia de esta rejilla e índice ANTES de encenderla
                heldVase.currentPlate = this;
                heldVase.spawnIndex = i;
                heldVase.ClearHeldReference();

                // 3. Movemos la vasija al spawnPoint y la volvemos a activar
                heldVase.transform.SetPositionAndRotation(spawns[i].position, spawns[i].rotation);
                heldVase.UpdateSandVisuals();
                heldVase.gameObject.SetActive(true);

                // Aseguramos que se pueda volver a agarrar
                if (heldVase.TryGetComponent(out PickToInventory pickScript))
                {
                    pickScript.canBePicked = true;
                }

                CheckPlateCondition();
                return true;
            }
        }

        return false; // Los 4 spawns están ocupados
    }

    public void ReleaseSpawn(int index)
    {
        if (index >= 0 && index < occupiedSpawns.Length && occupiedSpawns[index] != null)
        {
            occupiedSpawns[index] = null;
            usedSpawns--;
            CheckPlateCondition();
        }
    }

    private void CheckPlateCondition()
    {
        int currentSand = 0;

        for (int i = 0; i < occupiedSpawns.Length; i++)
        {
            if (occupiedSpawns[i] != null && occupiedSpawns[i].TryGetComponent(out PlateVase vase))
            {
                currentSand += vase.sandLevel;
            }
        }

        bool isCorrect = (currentSand == targetSandLevel);
        Debug.Log($"{gameObject.name} -> UsedSpawns: {usedSpawns} | Arena: {currentSand}/{targetSandLevel} | Correcto: {isCorrect}");
    }
}
