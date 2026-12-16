using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObeliskOnWin : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] ColumnsOnWin Columns;
    [SerializeField] SpherePuzzleManager Sphere;
    [SerializeField] LevelThreeHieroglyficsOnWin Owl;
    [SerializeField] RiverPuzzleManager Board;
    [SerializeField] Transform obeliskTransform;
    [SerializeField] CameraShake shake;
    [SerializeField] AudioSource ObeliskMoveSound;
    [SerializeField] BoxCollider buttonColl;


    private int counter;
    private bool hasWon;

    private Vector3 initialPosition;
    private float targetDepth = -12f;
    private float moveDuration = 5f;

    private void Awake()
    {
        Columns.ColumnsOnWinAction += UpdateObelisk;
        Sphere.SphereCompletedAction += UpdateObelisk;
        Owl.OnWinAction += UpdateObelisk;
        Board.OnWin += UpdateObelisk;

        initialPosition = obeliskTransform.position;
    }

    private void UpdateObelisk()
    {
        if (hasWon || counter > 3) return;

        float stepSize = targetDepth / 4f;
        float targetY = obeliskTransform.position.y + stepSize;

        Vector3 targetPosition = new Vector3(
            obeliskTransform.position.x,
            targetY,
            obeliskTransform.position.z
        );

        counter++;
        bool ultimo = counter >= 4;
        StartCoroutine(MoveObelisk(obeliskTransform.position, targetPosition, ultimo));

        if (ultimo)
        {
            hasWon = true;
            buttonColl.enabled = true;
        }
    }

    private IEnumerator MoveObelisk(Vector3 start, Vector3 end, bool ultimo = false)
    {
        shake.TriggerShake(moveDuration, 0.1f);
        ObeliskMoveSound.Play();
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            obeliskTransform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        obeliskTransform.position = end;
        if (ultimo) StartCoroutine(PrenderBoton()); // el boton queda en posicion: se prende su brillo
    }

    [Header("Brillo del boton al quedar en posicion")]
    [SerializeField] Color colorBoton = new Color(1f, 0.75f, 0.2f);
    [SerializeField] float intensidadBoton = 2f;

    private IEnumerator PrenderBoton()
    {
        if (buttonColl == null) yield break;
        var mats = new List<Material>();
        foreach (var r in buttonColl.GetComponentsInChildren<Renderer>())
            foreach (var m in r.materials)
                if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; mats.Add(m); }
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 1.5f;
            foreach (var m in mats) m.SetColor("_EmissionColor", colorBoton * (intensidadBoton * Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
    }
}