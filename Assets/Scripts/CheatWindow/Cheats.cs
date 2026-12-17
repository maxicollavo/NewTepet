using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheats : MonoBehaviour
{
    [Header("PrimerNivel")]
    [SerializeField] GameObject piezaTablero;
    [SerializeField] BoardPuzzleManager boardManager_NivelUno;

    public void ActivarPiezaTableroNivelUno()
    {
        piezaTablero.SetActive(true);
        boardManager_NivelUno.pieceOnBoard = true;
    }
}
