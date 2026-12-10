using UnityEngine;

public class BeetleLizardOnWin : MonoBehaviour
{
    [SerializeField] Lvl4_PuzzleManager mainPuzzleManager;
    [SerializeField] RiverPuzzleManager manager;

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
        AudioManager.Instance.PlaySound("WinObject"); // puzzle de pieza resuelto
    }
}