using System;
using System.Collections;
using UnityEngine;

public class PressurePlateSpawnManager : MonoBehaviour
{
    public event Action OnPlateStateChanged;

    [Header("Puntos de Spawn (4 por rejilla)")]
    [SerializeField] private Transform[] spawns;

    [Header("Objetivo de esta rejilla")]
    [SerializeField] private int targetSandLevel;

    [HideInInspector] public int usedSpawns { get; private set; }
    public bool isConfirmed { get; private set; }

    private GameObject[] occupiedSpawns;
    private bool isPlacing;

    private void Awake()
    {
        occupiedSpawns = new GameObject[spawns.Length];
    }

    public bool CanPlaceVase()
    {
        if (isPlacing) return false;

        for (int i = 0; i < spawns.Length; i++)
        {
            if (occupiedSpawns[i] == null) return true;
        }
        return false;
    }

    public void PlaceVaseWithParabola(PlateVase heldVase, ObjectsToPick requiredObj)
    {
        if (heldVase == null || !CanPlaceVase()) return;

        for (int i = 0; i < spawns.Length; i++)
        {
            if (occupiedSpawns[i] == null)
            {
                StartCoroutine(PlaceVaseCoroutine(heldVase, i, requiredObj));
                return;
            }
        }
    }

    private IEnumerator PlaceVaseCoroutine(PlateVase heldVase, int spawnIndex, ObjectsToPick requiredObj)
    {
        isPlacing = true;

        occupiedSpawns[spawnIndex] = heldVase.gameObject;
        usedSpawns++;
        PickedObjData.Instance.MarkAsThrowed(requiredObj, false);

        Transform handVaseTransform = HandVaseVisual.Instance != null
            ? HandVaseVisual.Instance.GetHandVaseTransform(heldVase.vaseIndex)
            : null;

        GameObject flyingDummy = null;

        if (handVaseTransform != null && ParabolaController.Instance != null)
        {
            flyingDummy = Instantiate(handVaseTransform.gameObject, handVaseTransform.position, handVaseTransform.rotation);
            heldVase.ClearHeldReference();

            ParabolaController.Instance.FollowParabolaTo(flyingDummy.transform, spawns[spawnIndex]);
            yield return new WaitForSeconds(0.7f);

            Destroy(flyingDummy);
        }
        else
        {
            heldVase.ClearHeldReference();
        }

        heldVase.currentPlate = this;
        heldVase.spawnIndex = spawnIndex;
        heldVase.transform.SetPositionAndRotation(spawns[spawnIndex].position, spawns[spawnIndex].rotation);
        heldVase.UpdateSandVisuals();
        heldVase.gameObject.SetActive(true);

        if (heldVase.TryGetComponent(out PickToInventory pickScript))
        {
            pickScript.canBePicked = true;
        }

        AudioManager.Instance.PlaySound("Grab");
        CheckPlateCondition();

        isPlacing = false;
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

    public void OnVaseSandChanged()
    {
        CheckPlateCondition();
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

        bool wasConfirmed = isConfirmed;
        isConfirmed = (currentSand == targetSandLevel);

        if (isConfirmed && !wasConfirmed)
        {
            Debug.Log($"[BASE CONFIRMADA] {gameObject.name} alcanzó {currentSand}/{targetSandLevel} de arena.");
        }
        else if (!isConfirmed && wasConfirmed)
        {
            Debug.Log($"[BASE DESCONFIRMADA] {gameObject.name} ahora tiene {currentSand}/{targetSandLevel} de arena.");
        }

        OnPlateStateChanged?.Invoke();
    }
}
