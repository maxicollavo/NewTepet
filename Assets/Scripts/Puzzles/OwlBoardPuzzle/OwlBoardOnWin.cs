using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class OwlBoardOnWin : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private bool shouldLookAtOnWin;

    [Header("Referencias")]
    [SerializeField] BoardPuzzleManager manager;
    [SerializeField] Animator anim;
    [SerializeField] ParticleSystem OnBoardWin;
    [SerializeField] BoxCollider owlColl;
    [SerializeField] AudioSource WinBoxSound;
    [SerializeField] AudioSource WinSound;

    [Header("Cámara y Tiempos (si Should Look At On Win está activo)")]
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private Transform lookAtTarget;
    [SerializeField] private float rotationDuration = 2f;
    [SerializeField] private float openBoxDelay = 0.5f;
    [SerializeField] private float holdDuration = 1;

    private void Awake()
    {
        manager.delayBackToGameplayOnWin = shouldLookAtOnWin;
        manager.OnWin += OnWinMethod;
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.OnWin -= OnWinMethod;
        }
    }

    private void OnWinMethod(BoardPuzzleManager manager)
    {
        if (shouldLookAtOnWin)
        {
            StartCoroutine(OnWinCoroutine());
        }
        else
        {
            PlayWinFeedback();
        }
    }

    private void PlayWinFeedback()
    {
        if (anim != null) anim.SetTrigger("Open");
        if (OnBoardWin != null) OnBoardWin.Play();
        if (WinBoxSound != null) WinBoxSound.Play();
        if (WinSound != null) WinSound.Play();
        if (owlColl != null) owlColl.enabled = false;
    }

    private IEnumerator OnWinCoroutine()
    {
        NewEventManager.TriggerCinematic();
        manager.ForceClosePuzzleCameraForCinematic();

        if (cam != null && lookAtTarget != null)
        {
            Transform mainCam = Camera.main.transform;
            cam.transform.SetPositionAndRotation(mainCam.position, mainCam.rotation);
            cam.LookAt = null;
            cam.Priority = 100;
            cam.gameObject.SetActive(true);

            Quaternion startRot = cam.transform.rotation;
            Vector3 dirToTarget = (lookAtTarget.position - cam.transform.position).normalized;
            Quaternion targetRot = Quaternion.LookRotation(dirToTarget);

            float elapsed = 0f;
            while (elapsed < rotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / rotationDuration);
                cam.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }

            cam.transform.rotation = targetRot;
        }

        yield return new WaitForSeconds(openBoxDelay);

        PlayWinFeedback();

        yield return new WaitForSeconds(holdDuration);

        if (cam != null)
        {
            cam.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(0.5f);

        manager.BackToGameplay();
    }
}
