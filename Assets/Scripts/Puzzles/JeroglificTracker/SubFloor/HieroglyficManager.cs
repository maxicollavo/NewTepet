using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;

public class HieroglyficManager : MonoBehaviour
{
    public Action<HieroglyficManager> OnWinAction;

    private int counter;
    [HideInInspector] public bool hasWonPuzzle;
    [SerializeField] PlayableDirector cinematic;
    [SerializeField] Light[] lights;

    [Header("References")]
    [SerializeField] CinemachineCamera cam;
    private CinemachineBrain brain;
    [SerializeField] Transform lookAtTarget;
    [SerializeField] Light[] owlLights;
    [SerializeField] OwlManager owlManager;
    [SerializeField] AudioSource OpenTramp3DSound;

    private bool hasEndedCinematic;
    public ParticleSystem rocksParticle;
    public GameObject RockGO;
    public static HieroglyficManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();
    }

    public void CheckToUpdateCounter()
    {
        if (hasEndedCinematic) return;

        counter++;
        CheckPuzzleWin();
    }

    public void CheckPuzzleWin()
    {
        if (hasEndedCinematic) return;

        if (counter == 2 && owlManager.hasWon)
        {
            NewEventManager.TriggerFreeze(true);
            hasWonPuzzle = true;
            OnWinAction?.Invoke(this);
            owlManager.DeactivateColliders();
            StartCoroutine(Cinematic());
        }
    }

    private IEnumerator Cinematic()
    {
        if (cam != null && cam.gameObject.activeInHierarchy)
        {
            cam.LookAt = null;
            cam.gameObject.SetActive(false);
            yield return null;

            if (brain != null)
            {
                while (brain.IsBlending)
                    yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.5f);
        }

        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Puzzle);
        HandsManager.Instance.LockPose = true;
        yield return new WaitForSeconds(HandsManager.Instance.PoseDuration);

        NewEventManager.TriggerCinematic();
        cam.LookAt = null;

        if (Camera.main != null)
        {
            cam.transform.SetPositionAndRotation(Camera.main.transform.position, Camera.main.transform.rotation);
        }

        cam.gameObject.SetActive(true);
        yield return null;

        cam.LookAt = lookAtTarget;
        yield return new WaitForSeconds(0.25f);

        OpenTramp3DSound.Play();

        yield return new WaitForSeconds(0.5f);
        foreach (var light in lights)
        {
            light.intensity = 5;
        }

        yield return new WaitForSeconds(1f);
        cinematic.Play();
        AudioManager.Instance.PlaySound("OpenTramp");
        RockGO.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.5f);

        AudioManager.Instance.PlaySound("StoneParticleSound");
        yield return new WaitForSeconds(0.5f);

        AudioManager.Instance.PlaySound("StopBall");
        yield return new WaitForSeconds(1f);

        cam.LookAt = null;
        cam.gameObject.SetActive(false);
        yield return null;

        if (brain != null)
        {
            while (brain.IsBlending)
                yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        foreach (var light in lights)
        {
            light.intensity = 30;
        }

        HandsManager.Instance.LockPose = false;
        HandsManager.Instance.SetPose(HandPose.Gameplay);
        hasEndedCinematic = true;

        yield return new WaitForSeconds(0.5f);
        NewEventManager.TriggerFreeze(false);
        NewEventManager.TriggerGameplay();
    }
}
