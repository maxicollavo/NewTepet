using System;
using System.Collections;
using UnityEngine;

public class SpherePuzzleManager : MonoBehaviour
{
    [Header("General References")]
    public Action<SpherePuzzleManager> OnWinAction;
    private bool hasWon;
    public Animator mimicAnim;
    [SerializeField] private MeshRenderer sphereRenderer;
    private Material emissiveMat;

    [Header("If is on level one")]
    public Animator openDoor;
    public AudioSource WinSound;

    [Header("If is on level three")]
    public bool isOnLevelThree;
    [SerializeField] BoxCollider owlColl;
    [SerializeField] GameObject owlLights;
    public Action SphereCompletedAction;

    private void Start()
    {
        foreach (var mat in sphereRenderer.sharedMaterials)
        {
            if (mat.name.Contains("Emissive"))
            {
                emissiveMat = mat;
                break;
            }
        }
    }

    public void OnWin()
    {
        if (hasWon) return;
        hasWon = true;
        Debug.Log("¡Puzzle resuelto!");
        emissiveMat = sphereRenderer.material;
        StartCoroutine(WinSequence());
        StartCoroutine(PrenderLineas()); // lineas de arriba y abajo de las imagenes
    }

    private IEnumerator WinSequence()
    {
        int blinkCount = 3;

        for (int i = 0; i < blinkCount; i++)
        {
            emissiveMat.SetColor("_EmissionColor", Color.yellow);
            yield return new WaitForSeconds(0.3f);

            emissiveMat.SetColor("_EmissionColor", Color.black);
            yield return new WaitForSeconds(0.3f);
        }

        emissiveMat.SetColor("_EmissionColor", Color.yellow);
        yield return new WaitForSeconds(0.5f);
        if (isOnLevelThree)
        {
            SphereCompletedAction?.Invoke();
            owlColl.enabled = true;
            owlLights.SetActive(true);
        }
        else
        {
            openDoor.SetTrigger("Open");
            NewEventManager.TriggerDoorOpen();
            WinSound.Play();
        }

        yield return new WaitForSeconds(1f);
        mimicAnim.SetBool("CanStart", false);
        NewEventManager.TriggerGameplay();

    }

    [Header("Lineas al ganar")]
    [SerializeField] Texture lineasEmision;
    [SerializeField] Color colorLineas = new Color(1f, 0.75f, 0.2f);
    [SerializeField] float intensidadLineas = 3f;

    private IEnumerator PrenderLineas()
    {
        if (lineasEmision == null || sphereRenderer == null) yield break;
        Material mat = null;
        foreach (var m in sphereRenderer.materials) if (m.HasProperty("_EmissionMap") && m.HasProperty("_BaseMap")) { mat = m; break; }
        if (mat == null) yield break;
        mat.SetTexture("_EmissionMap", lineasEmision);
        mat.EnableKeyword("_EMISSION");
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 1.2f;
            mat.SetColor("_EmissionColor", colorLineas * (intensidadLineas * Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
    }
}
