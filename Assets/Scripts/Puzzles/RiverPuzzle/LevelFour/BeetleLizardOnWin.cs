using UnityEngine;

public class BeetleLizardOnWin : MonoBehaviour
{
    [SerializeField] Lvl4_PuzzleManager mainPuzzleManager;
    [SerializeField] RiverPuzzleManager manager;

    [Header("Que hace este puzzle al ganar")]
    [Tooltip("Escarabajo: prende el laser")]
    [SerializeField] bool activaLaser;
    [Tooltip("Cocodrilo: los anillos se levantan y ya se pueden mover")]
    [SerializeField] AnillosDespiertan anillos;

    private void Awake()
    {
        manager.OnWin += OnWinMethod;
    }

    private void OnWinMethod()
    {
        PuzzleOnWin();
    }

    private void PuzzleOnWin()
    {
        mainPuzzleManager.PuzzleSolved();
        if (activaLaser) mainPuzzleManager.ActivarLaser();
        if (anillos != null) anillos.Despertar();
        AudioManager.Instance.PlaySound("WinObject");
    }
}
