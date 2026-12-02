using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PieceBoxOnWin : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TrackerManager manager;
    [SerializeField] CinemachineCamera cinematicCam;
    [SerializeField] BoxCollider interactorColl;
    [SerializeField] BoxCollider pieceColl;
    private CinemachineBrain brain;
    [SerializeField] Animator boxAnim;
    [SerializeField] Transform lookAtTarget;
    Transform originalLookAt;
    [SerializeField] AudioSource WinBoxSound;
    [SerializeField] AudioSource WinSound;

    void Start()
    {
        manager.HieroglyphCompletedAction += Win;

        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    void Win(TrackerManager manager)
    {
        StartCoroutine(Cinematic());
    }

    private IEnumerator Cinematic()
    {
        NewEventManager.TriggerCinematic();
        cinematicCam.gameObject.SetActive(true);

        yield return new WaitForSeconds(GameManager.Instance.CameraTransitionTime);

        AudioManager.Instance.PlaySound("SlideClick");
        boxAnim.SetTrigger("Open");
        AudioManager.Instance.PlaySound("OpenBox");

        yield return new WaitForSeconds(1f);

        cinematicCam.gameObject.SetActive(false);
        pieceColl.enabled = true;
        NewEventManager.TriggerGameplay();
    }
}