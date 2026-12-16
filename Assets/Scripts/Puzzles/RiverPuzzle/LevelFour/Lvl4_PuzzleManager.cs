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
            StartCoroutine(EsconderPuerta());
        }
    }

    // la puerta baja y despues desaparece (antes quedaba a medio bajar / flotando en la sala de la esfinge)
    private System.Collections.IEnumerator EsconderPuerta()
    {
        yield return null;
        yield return null;
        float largo = door.GetCurrentAnimatorStateInfo(0).length;
        var siguiente = door.GetNextAnimatorStateInfo(0);
        if (siguiente.length > 0f) largo = siguiente.length;
        yield return new WaitForSeconds(Mathf.Clamp(largo, 0.5f, 10f) + 0.2f);
        door.gameObject.SetActive(false);
    }

    public void ActivarLaser()
    {
        if (laser != null) laser.SetActive(true);
    }
}
