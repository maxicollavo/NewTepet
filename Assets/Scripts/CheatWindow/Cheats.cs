using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheats : MonoBehaviour
{
    [Header("PrimerNivel")]
    [SerializeField] GameObject piezaTablero;
    [SerializeField] BoardPuzzleManager boardManager_NivelUno;

    [SerializeField] GameObject esferaBase;
    [SerializeField] BoxCollider colliderBase;
    [SerializeField] MimicSphereActions mimicSphere;

    public void ActivarPiezaTableroNivelUno()
    {
        piezaTablero.SetActive(true);
        boardManager_NivelUno.pieceOnBoard = true;
    }

    public void ActivarEsferaNivelUno()
    {
        esferaBase.SetActive(true);
        colliderBase.enabled = false;
        mimicSphere.mimicSphereAnim.SetBool("CanStart", true);
    }
}
