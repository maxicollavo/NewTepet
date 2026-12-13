using System;
using System.Collections;
using UnityEngine;

public class FollowMouseClick : MonoBehaviour
{
    public Transform emitterObject;
    LineRenderer lineRenderer;

    private Camera cam;
    Plane pared;   // la pared del jeroglifico (el Trail esta parado sobre ella, mirando igual que la pared)

    private bool onPause;

    // las particulas (jeroglificos chiquitos) y trails del puntero: solo salen mientras se mantiene el click
    ParticleSystem[] particulas;
    TrailRenderer[] trails;
    bool emitiendo = true;

    private void OnEnable()
    {
        NewEventManager.OnPaused += PauseTriggered;
    }

    private void OnDisable()
    {
        lineRenderer.enabled = false;
        if (particulas != null) Emitir(false);
        NewEventManager.OnPaused -= PauseTriggered;
    }

    private void PauseTriggered(bool state)
    {
        onPause = state;
        Debug.Log(state);
    }

    private void Awake()
    {
        lineRenderer = emitterObject.gameObject.GetComponent<LineRenderer>();
        particulas = GetComponentsInChildren<ParticleSystem>(true);
        trails = GetComponentsInChildren<TrailRenderer>(true);
        // que las particulas queden donde salieron (estela) y no viajen pegadas al mouse
        foreach (var p in particulas) { if (!p) continue; var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.World; }
        Emitir(false);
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
        foreach (var t in trails) if (t) t.emitting = si;
    }

    private IEnumerator Start()
    {
        cam = Camera.main;
        pared = new Plane(transform.forward, transform.position);
        lineRenderer.positionCount = 2;

        yield return null; // espera un frame
        gameObject.SetActive(false);
    }


    void Update()
    {
        if (!gameObject.activeInHierarchy || onPause) return;

        if (Input.GetMouseButton(0))
        {
            lineRenderer.enabled = true;
            Ray rayo = cam.ScreenPointToRay(Input.mousePosition);
            if (!pared.Raycast(rayo, out float dist)) return;   // funciona con paredes rectas o en diagonal (nivel 2)
            Vector3 worldPos = rayo.GetPoint(dist);

            if (!emitiendo) { foreach (var t in trails) if (t) t.Clear(); }   // que el trail no una el punto viejo con el nuevo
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