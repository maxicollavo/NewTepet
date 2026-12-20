using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatOnWin : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private bool shouldLookAtOnWin;

    [Header("Referencias")]
    [SerializeField] Animator boxAnim;
    [SerializeField] TrackerManager manager;
    [SerializeField] ParticleSystem WinParticleCat;
    [SerializeField] BoxCollider[] colliders;
    [SerializeField] AudioSource WinBoxSound;
    [SerializeField] AudioSource WinSound;

    [Header("Luces (se atenúan antes de rotar)")]
    [SerializeField] private Light[] targetLights;
    [SerializeField] private float dimmedIntensity = 5f;
    [SerializeField] private float lightFadeDuration = 0.75f;
    [SerializeField] private bool restoreLightsOnEnd = true;

    [Header("Rotación de Cámara del Puzzle (si Should Look At On Win está activo)")]
    [SerializeField] private Transform lookAtTarget;
    [SerializeField] private float rotationDuration = 2f;
    [SerializeField] private float openBoxDelay = 1f;
    [SerializeField] private float holdDuration = 1.5f;
    [SerializeField] private float returnRotationDuration = 1.5f;

    public bool HasWon;
    private float[] originalIntensities;

    private void Awake()
    {
        if (manager != null)
        {
            manager.delayExitOnWin = shouldLookAtOnWin;
            manager.HieroglyphCompletedAction += OnWinMethod;
        }
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.HieroglyphCompletedAction -= OnWinMethod;
        }
    }

    public void OnWinMethod()
    {
        if (HasWon) return;
        HasWon = true;

        if (shouldLookAtOnWin)
        {
            StartCoroutine(OnWinCoroutine());
        }
        else
        {
            PlayWinFeedback();
        }
    }

    private void OnWinMethod(TrackerManager manager)
    {
        OnWinMethod();
    }

    private void PlayWinFeedback()
    {
        if (boxAnim != null) boxAnim.SetTrigger("Open");
        if (WinParticleCat != null) WinParticleCat.Play();
        if (WinSound != null) WinSound.Play();
        if (WinBoxSound != null) WinBoxSound.Play();

        if (colliders != null)
        {
            foreach (var collider in colliders)
            {
                if (collider != null)
                    collider.enabled = false;
            }
        }
    }

    private IEnumerator FadeLights(bool dim)
    {
        if (targetLights == null || targetLights.Length == 0) yield break;

        if (dim)
        {
            originalIntensities = new float[targetLights.Length];
            for (int i = 0; i < targetLights.Length; i++)
            {
                if (targetLights[i] != null)
                    originalIntensities[i] = targetLights[i].intensity;
            }
        }

        float elapsed = 0f;
        float[] startIntensities = new float[targetLights.Length];
        for (int i = 0; i < targetLights.Length; i++)
        {
            if (targetLights[i] != null)
                startIntensities[i] = targetLights[i].intensity;
        }

        while (elapsed < lightFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / lightFadeDuration);

            for (int i = 0; i < targetLights.Length; i++)
            {
                if (targetLights[i] == null) continue;
                float targetVal = dim ? dimmedIntensity : (originalIntensities != null && i < originalIntensities.Length ? originalIntensities[i] : startIntensities[i]);
                targetLights[i].intensity = Mathf.Lerp(startIntensities[i], targetVal, t);
            }

            yield return null;
        }

        for (int i = 0; i < targetLights.Length; i++)
        {
            if (targetLights[i] == null) continue;
            targetLights[i].intensity = dim ? dimmedIntensity : (originalIntensities != null && i < originalIntensities.Length ? originalIntensities[i] : startIntensities[i]);
        }
    }

    private IEnumerator OnWinCoroutine()
    {
        NewEventManager.TriggerCinematic();
        manager.PreparePuzzleCameraForWinCinematic();

        yield return StartCoroutine(FadeLights(true));

        Transform puzzleCam = manager.PuzzleCameraTransform;
        Quaternion originalCamRotation = puzzleCam != null ? puzzleCam.rotation : Quaternion.identity;

        if (puzzleCam != null && lookAtTarget != null)
        {
            Quaternion startRot = puzzleCam.rotation;
            Vector3 dirToTarget = (lookAtTarget.position - puzzleCam.position).normalized;
            Quaternion targetRot = Quaternion.LookRotation(dirToTarget);

            float elapsed = 0f;
            while (elapsed < rotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / rotationDuration);
                puzzleCam.rotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }

            puzzleCam.rotation = targetRot;
        }

        yield return new WaitForSeconds(openBoxDelay);

        PlayWinFeedback();

        yield return new WaitForSeconds(holdDuration);

        if (puzzleCam != null && lookAtTarget != null)
        {
            Quaternion currentRot = puzzleCam.rotation;
            float elapsed = 0f;
            while (elapsed < returnRotationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / returnRotationDuration);
                puzzleCam.rotation = Quaternion.Slerp(currentRot, originalCamRotation, t);
                yield return null;
            }

            puzzleCam.rotation = originalCamRotation;
        }

        if (restoreLightsOnEnd)
        {
            yield return StartCoroutine(FadeLights(false));
        }

        manager.TurnPuzzleCamera(false);

        manager.ExitToGameplayAfterCinematic();
    }
}
