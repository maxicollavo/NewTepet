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

    private void OnEnable()
    {
        NewEventManager.OnPaused += PauseTriggered;
    }

    private void OnDisable()
    {
        lineRenderer.enabled = false;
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

            transform.position = worldPos;

            if (lineRenderer != null && emitterObject != null)
            {
                lineRenderer.SetPosition(0, emitterObject.position);
                lineRenderer.SetPosition(1, worldPos);
            }
        }
        else if (lineRenderer != null)
        {
            lineRenderer.SetPosition(0, Vector3.zero);
            lineRenderer.SetPosition(1, Vector3.zero);
        }
    }
}