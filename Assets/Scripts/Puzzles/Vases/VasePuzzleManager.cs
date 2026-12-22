using System;
using UnityEngine;

public class VasePuzzleManager : MonoBehaviour
{
    public Action<VasePuzzleManager> OnWin;

    [SerializeField] private PressurePlateSpawnManager[] plates;

    [SerializeField] private Animator[] anims;

    public bool HasWon { get; private set; }

    private void Start()
    {
        if (plates == null || plates.Length == 0)
        {
            plates = GetComponentsInChildren<PressurePlateSpawnManager>();
        }

        for (int i = 0; i < plates.Length; i++)
        {
            if (plates[i] != null)
            {
                plates[i].OnPlateStateChanged += CheckAllPlatesConfirmed;
            }
        }
    }

    private void OnDestroy()
    {
        if (plates == null) return;

        for (int i = 0; i < plates.Length; i++)
        {
            if (plates[i] != null)
            {
                plates[i].OnPlateStateChanged -= CheckAllPlatesConfirmed;
            }
        }
    }

    private void CheckAllPlatesConfirmed()
    {
        if (HasWon) return;

        for (int i = 0; i < plates.Length; i++)
        {
            if (plates[i] == null || !plates[i].isConfirmed)
            {
                return;
            }
        }

        WinPuzzle();
    }

    private void WinPuzzle()
    {
        HasWon = true;

        foreach (var anim in anims)
            anim.SetTrigger("Open");

        OnWin?.Invoke(this);
    }
}
