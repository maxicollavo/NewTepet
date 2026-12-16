using UnityEngine;

public class Lvl4_PuzzleManager : MonoBehaviour
{
    [HideInInspector] public int winCounter;
    private int doorGoal = 2;

    [SerializeField] private GameObject laser;
    [SerializeField] private Animator door;
    [SerializeField] AudioSource doorSound;

    private void OnEnable()
    {
        NewEventManager.LvlFour_OnPuzzleSolved += PuzzleSolved;
    }

    private void OnDisable()
    {
        NewEventManager.LvlFour_OnPuzzleSolved -= PuzzleSolved;
    }

    // Cuenta los puzzles resueltos: con los dos se abre la puerta.
    // El laser ya no sale con el primero que ganes: lo prende el puzzle del escarabajo (ActivarLaser).
    public void PuzzleSolved()
    {
        winCounter++;

        if (winCounter == doorGoal)
        {
            door.SetTrigger("Open");
            doorSound.Play();
        }
    }

    public void ActivarLaser()
    {
        if (laser != null) laser.SetActive(true);
    }
}
