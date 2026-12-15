using System.Collections;
using UnityEngine;

public class TorchFireEffect : MonoBehaviour
{
    [Header("Fuego y sonido")]
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private AudioSource fireSound;

    [Header("Luces (opcionales)")]
    [SerializeField] private Light torchLightSource;
    [SerializeField] private Light ambientLightSource;

    [Header("Tiempos de fade")]
    [SerializeField] private float fadeInDuration = 1f;

    private float originalLightIntensity;
    private float originalAmbientIntensity;
    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (fireParticles == null)
            fireParticles = GetComponentInChildren<ParticleSystem>(true);

        if (torchLightSource != null)
            originalLightIntensity = torchLightSource.intensity;

        if (ambientLightSource != null)
            originalAmbientIntensity = ambientLightSource.intensity;
    }

    public void TurnOnFire()
    {
        Debug.Log($"[TorchFireEffect] TurnOnFire en '{name}', activeInHierarchy={gameObject.activeInHierarchy}, ps={(fireParticles ? fireParticles.name : "NULL")}");
        StartFade(0f, 1f, fadeInDuration);
    }

    private void StartFade(float fromAlpha, float toAlpha, float duration)
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeFireRoutine(fromAlpha, toAlpha, duration));
    }

    private IEnumerator FadeFireRoutine(float fromAlpha, float toAlpha, float duration)
    {
        float elapsed = 0f;
        ParticleSystem ps = fireParticles;

        if (ps != null)
        {
            if (!ps.gameObject.activeInHierarchy)
                ps.gameObject.SetActive(true);

            if (!ps.isPlaying)
                ps.Play(true);
        }

        if (fireSound != null && !fireSound.isPlaying && toAlpha > 0f)
            fireSound.Play();

        if (torchLightSource != null)
            torchLightSource.enabled = true;

        if (ambientLightSource != null)
        {
            ambientLightSource.gameObject.SetActive(true);
            ambientLightSource.enabled = true;
        }

        Color startColor = ps != null
            ? ps.main.startColor.color
            : Color.white;

        float startIntensity = torchLightSource != null ? torchLightSource.intensity : 0f;
        float startAmbient = ambientLightSource != null ? ambientLightSource.intensity : 0f;

        float targetIntensity = Mathf.Approximately(toAlpha, 0f) ? 0f : originalLightIntensity;
        float targetAmbient = Mathf.Approximately(toAlpha, 0f) ? 0f : originalAmbientIntensity;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

            if (ps != null)
            {
                var main = ps.main;
                float currentAlpha = Mathf.Lerp(fromAlpha, toAlpha, t);
                main.startColor = new Color(startColor.r, startColor.g, startColor.b, currentAlpha);
            }

            if (torchLightSource != null)
                torchLightSource.intensity = Mathf.Lerp(startIntensity, targetIntensity, t);

            if (ambientLightSource != null)
                ambientLightSource.intensity = Mathf.Lerp(startAmbient, targetAmbient, t);

            yield return null;
        }

        if (ps != null)
        {
            var main = ps.main;
            main.startColor = new Color(startColor.r, startColor.g, startColor.b, toAlpha);
        }

        if (torchLightSource != null)
            torchLightSource.intensity = targetIntensity;

        if (ambientLightSource != null)
            ambientLightSource.intensity = targetAmbient;

        if (Mathf.Approximately(toAlpha, 0f))
        {
            if (ps != null)
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            if (fireSound != null)
                fireSound.Stop();

            if (ambientLightSource != null)
                ambientLightSource.gameObject.SetActive(false);
        }

        fadeRoutine = null;
    }
}