using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheats : MonoBehaviour
{
    public enum NumeroPuerta
    {
        Puerta_2,
        Puerta_7,
        Puerta_9,
        Puerta_28,
        Salida
    }

    public enum NivelSpawn
    {
        Intro,
        Nivel_1,
        Nivel_2,
        Nivel_3,
        Nivel_4,
        Nivel_5
    }

    [System.Serializable]
    public struct CheatObjetoData
    {
        public ObjectsToPick tipoObjeto;
        public GameObject objetoEnEscena;
    }

    [System.Serializable]
    public struct PuzzleEsferaData
    {
        public string nombrePuzzle;
        public GameObject esferaBase;
        public BoxCollider colliderBase;
        public MimicSphereActions mimicSphere;
    }

    [Header("PrimerNivel")]
    [SerializeField] GameObject piezaTablero;
    [SerializeField] BoardPuzzleManager boardManager_NivelUno;

    [Header("Puzzles de Esfera")]
    [SerializeField] List<PuzzleEsferaData> puzzlesEsfera;

    [Header("SegundoNivel")]
    [SerializeField] List<CheatObjetoData> objetosDisponibles;
    [HideInInspector] public ObjectsToPick objetoSeleccionadoEnDebug;
    private bool mostrarPesoDebug = false;
    [SerializeField] List<Animator> doorAnims;
    [HideInInspector] public NumeroPuerta puertaSeleccionadaEnDebug;

    [Header("TercerNivel")]
    [SerializeField] Animator[] anims;
    [SerializeField] RiverPuzzleManager riverManager;
    [SerializeField] Renderer[] targetRenderers;
    [SerializeField] private Color emissionColor = Color.yellow;
    [SerializeField, Range(0f, 1f)] private float previewIntensity = 0.5f;

    [Header("Teleport Niveles")]
    [SerializeField] Transform playerTransform;
    [Tooltip("Asigna los 5 spawns en orden: Intro, Nivel 1, Nivel 2, Nivel 3, Nivel 4")]
    [SerializeField] List<Transform> levelSpawnPoints;
    [HideInInspector] public NivelSpawn nivelSeleccionadoEnDebug;
    [SerializeField] GameObject canvasBlackScreen;

    [Header("QuintoNivel")]
    [SerializeField] SarcoInteract sarcoInteractor;
    [SerializeField] private Animator[] animsCompuertas;
    [SerializeField] private Animator sarcoAnim;

    private void TeleportPlayerToLevel()
    {
        int index = (int)nivelSeleccionadoEnDebug;

        if (playerTransform == null || levelSpawnPoints == null || index < 0 || index >= levelSpawnPoints.Count || levelSpawnPoints[index] == null)
            return;

        Transform targetSpawn = levelSpawnPoints[index];

        CharacterController cc = playerTransform.gameObject.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerTransform.SetPositionAndRotation(targetSpawn.position, targetSpawn.rotation);

        if (cc != null) cc.enabled = true;
    }


    private IEnumerator TeleportPlayerCoroutine()
    {
        yield return null;
        canvasBlackScreen.SetActive(true);
        FadeBlackImage.Instance.StartFadeToBlack(2f);
        yield return new WaitForSecondsRealtime(3f);
        TeleportPlayerToLevel();
        yield return new WaitForSecondsRealtime(2f);
        FadeBlackImage.Instance.StartFadeFromBlack(2f);
        canvasBlackScreen.SetActive(false);
    }

    public void TeleportCallback()
    {
        StartCoroutine(TeleportPlayerCoroutine());
    }

    public void ActivarPiezaTableroNivelUno()
    {
        piezaTablero.SetActive(true);
        boardManager_NivelUno.pieceOnBoard = true;
    }

    public void ActivarEsfera(int indicePuzzle)
    {
        if (puzzlesEsfera == null || indicePuzzle < 0 || indicePuzzle >= puzzlesEsfera.Count)
            return;

        PuzzleEsferaData puzzle = puzzlesEsfera[indicePuzzle];

        if (puzzle.esferaBase != null)
            puzzle.esferaBase.SetActive(true);

        if (puzzle.colliderBase != null)
            puzzle.colliderBase.enabled = false;

        if (puzzle.mimicSphere != null && puzzle.mimicSphere.mimicSphereAnim != null)
            puzzle.mimicSphere.mimicSphereAnim.SetBool("CanStart", true);
    }

    public void ActivarObjetoSeleccionado()
    {
        GameObject objToRemove = null;

        if (objetosDisponibles != null)
        {
            foreach (var item in objetosDisponibles)
            {
                if (item.tipoObjeto == objetoSeleccionadoEnDebug)
                {
                    objToRemove = item.objetoEnEscena;
                    break;
                }
            }
        }

        ActivarObjetoEnMano(objetoSeleccionadoEnDebug, objToRemove);
    }

    public void ActivarObjetoEnMano(ObjectsToPick pickedObj, GameObject objToRemove)
    {
        if (objToRemove != null)
        {
            ObjectCreator.Instance.RemoveSpawnedObject(objToRemove);
            objToRemove.SetActive(false);
        }

        PickedObjData.Instance.MarkAsPicked(pickedObj);
        HandInventory.Instance.ShowObjectInHand(pickedObj);
    }

    public void AbrirPuertaSeleccionada()
    {
        int index = (int)puertaSeleccionadaEnDebug;

        if (doorAnims != null && index >= 0 && index < doorAnims.Count && doorAnims[index] != null)
        {
            doorAnims[index].SetTrigger("Open");
        }
    }

    public void ToggleMostrarPeso()
    {
        mostrarPesoDebug = !mostrarPesoDebug;
    }

    public void ActivarPuzzleRio()
    {
        riverManager.canEnterTable = true;

        foreach (var anim in anims)
            anim.SetTrigger("Open");

        foreach (var item in targetRenderers)
        {
            Material[] mats = item.materials;

            if (mats.Length > 0)
            {
                mats[0].EnableKeyword("_EMISSION");
                mats[0].SetColor("_EmissionColor", emissionColor * previewIntensity);
                item.materials = mats;
            }
        }
    }

    public void TerminarNivel5()
    {
        StartCoroutine(TerminarNivel5Coroutine());
    }

    public IEnumerator TerminarNivel5Coroutine()
    {
        foreach (var anim in animsCompuertas)
            anim.SetTrigger("Open");
        yield return new WaitForSeconds(1.5f);
        sarcoAnim.SetTrigger("GoUp");
        yield return new WaitForSeconds(3.25f);
        sarcoInteractor.canInteract = true;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private void OnGUI()
    {
        #region UI Pesos
        if (!mostrarPesoDebug || WeightManager.Instance == null) return;

        float izq = WeightManager.Instance.leftWeight;
        float der = WeightManager.Instance.rightWeight;
        float result = Mathf.Abs(izq - der);
        int rounded = Mathf.RoundToInt(result);

        string texto = $"Peso: Izq {izq:0.##} | Der {der:0.##} | Total {rounded}";

        GUIStyle estilo = new GUIStyle(GUI.skin.box);
        estilo.fontSize = 16;
        estilo.fontStyle = FontStyle.Bold;
        estilo.alignment = TextAnchor.MiddleRight;
        estilo.normal.textColor = Color.white;

        float ancho = 280f;
        float alto = 32f;
        Rect posicionArribaDerecha = new Rect(Screen.width - ancho - 15f, 15f, ancho, alto);

        GUI.Box(posicionArribaDerecha, texto, estilo);
        #endregion
    }
#endif
}
