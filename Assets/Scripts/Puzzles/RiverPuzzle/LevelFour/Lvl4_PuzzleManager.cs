using UnityEngine;

public class Lvl4_PuzzleManager : MonoBehaviour
{
    [HideInInspector] public int winCounter;
    private int laserGoal = 1;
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

    public void PuzzleSolved()
    {
        winCounter++;

        if (winCounter == laserGoal)
            laser.SetActive(true);

        if (winCounter == doorGoal)
        {
            door.SetTrigger("Open");
            doorSound.Play();
        }
    }
}
