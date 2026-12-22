using System;
using System.Collections;
using UnityEngine;

public class FollowMouseClick : MonoBehaviour
{
    public Transform emitterObject;
    LineRenderer lineRenderer;

    [Header("Audio")]
    [SerializeField] private AudioSource laserAudio;
    [Tooltip("Segundos que tarda el sonido del laser en llegar a su volumen (arranca despacito)")]
    [SerializeField] private float fadeInLaser = 1f;
    private float volumenLaser = 1f;
    private Coroutine fadeLaser;

    private Camera cam;
    Plane pared;

    private bool onPause;

    ParticleSystem[] particulas;
    TrailRenderer[] trails;
    bool emitiendo = true;

    private void OnEnable()
    {
        NewEventManager.OnPaused += PauseTriggered;
        AjustarPared();
    }

    // El Trail es uno solo para todos los jeroglificos: cada vez que se prende
    // arma el plano sobre la pared que esta mirando la camara del puzzle.
    // (antes quedaba fijo en el jeroglifico del nivel 3 y en los demas el laser no aparecia)
    void AjustarPared()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        Ray centro = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(centro, out RaycastHit hit, 30f, ~0, QueryTriggerInteraction.Ignore))
            pared = new Plane(-cam.transform.forward, hit.point);
        else
            pared = new Plane(-cam.transform.forward, cam.transform.position + cam.transform.forward * 1.5f);
    }

    private void OnDisable()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = false;

        if (particulas != null)
            Emitir(false);

        if (laserAudio != null && laserAudio.isPlaying)
            laserAudio.Stop();

        NewEventManager.OnPaused -= PauseTriggered;
    }

    private void PauseTriggered(bool state)
    {
        onPause = state;

        if (laserAudio != null)
        {
            if (state && laserAudio.isPlaying)
                laserAudio.Pause();
            else if (!state && emitiendo)
                laserAudio.UnPause();
        }
    }

    private void Awake()
    {
        lineRenderer = emitterObject.gameObject.GetComponent<LineRenderer>();
        particulas = GetComponentsInChildren<ParticleSystem>(true);
        trails = GetComponentsInChildren<TrailRenderer>(true);

        if (laserAudio == null)
            laserAudio = GetComponent<AudioSource>();
        if (laserAudio != null)
            volumenLaser = laserAudio.volume; // el volumen que tiene en el Inspector es el final

        cam = Camera.main;
        pared = new Plane(transform.forward, transform.position);
        if (lineRenderer != null)
            lineRenderer.positionCount = 2;

        foreach (var p in particulas)
        {
            if (!p) continue;
            var m = p.main;
            m.simulationSpace = ParticleSystemSimulationSpace.World;
        }

        Emitir(false);

        gameObject.SetActive(false);
    }

    private void Start()
    {
        if (cam == null)
            cam = Camera.main;
    }

    void Emitir(bool si)
    {
        if (emitiendo == si) return;
        emitiendo = si;

        foreach (var p in particulas)
        {
            if (!p) continue;
            if (si) p.Play(true);
            else p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        foreach (var t in trails)
            if (t) t.emitting = si;

        if (laserAudio != null)
        {
            if (si)
            {
                if (!laserAudio.isPlaying)
                {
                    laserAudio.volume = 0f;
                    laserAudio.Play();
                    if (fadeLaser != null) StopCoroutine(fadeLaser);
                    fadeLaser = StartCoroutine(SubirVolumenLaser());
                }
            }
            else
            {
                if (fadeLaser != null) { StopCoroutine(fadeLaser); fadeLaser = null; }
                if (laserAudio.isPlaying)
                    laserAudio.Stop();
            }
        }
    }

    // sube el volumen del laser de 0 al del Inspector en fadeInLaser segundos
    IEnumerator SubirVolumenLaser()
    {
        float t = 0f;
        while (t < fadeInLaser)
        {
            if (!onPause) t += Time.unscaledDeltaTime;
            laserAudio.volume = Mathf.Lerp(0f, volumenLaser, t / fadeInLaser);
            yield return null;
        }
        laserAudio.volume = volumenLaser;
        fadeLaser = null;
    }

    void Update()
    {
        if (!gameObject.activeInHierarchy || onPause) return;

        if (Input.GetMouseButton(0))
        {
            lineRenderer.enabled = true;
            Ray rayo = cam.ScreenPointToRay(Input.mousePosition);
            if (!pared.Raycast(rayo, out float dist)) return;
            Vector3 worldPos = rayo.GetPoint(dist);

            if (!emitiendo) { foreach (var t in trails) if (t) t.Clear(); }
            transform.position = worldPos;
            Emitir(true);

            if (lineRenderer != null && emitterObject != null)
            {
                lineRenderer.SetPosition(0, emitterObject.position);
                lineRenderer.SetPosition(1, worldPos);
            }
        }
        else if (lineRenderer != null)
        {
            Emitir(false);
            lineRenderer.SetPosition(0, Vector3.zero);
            lineRenderer.SetPosition(1, Vector3.zero);
        }
    }
}
