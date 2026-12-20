using UnityEngine;

// Prende las lineas de la vasija segun cuanta arena tiene (1 linea por nivel).
// En la vasija del piso lee su PlateVase; en la copia de la mano lee la vasija que lleva el jugador.
// Solo lee el estado del puzzle, no lo cambia.
[RequireComponent(typeof(Renderer))]
public class VasijaLineas : MonoBehaviour
{
    [Tooltip("Solo para la copia de la mano: indice de la vasija (0-4). En la del piso dejar -1.")]
    public int vaseIndex = -1;
    [Tooltip("Textura de emision por nivel: [0] = 1 linea, [1] = 2 lineas, ...")]
    public Texture[] lineas;
    public Color color = new Color(1f, 0.79f, 0.2f);
    public float intensidad = 0.8f;
    public float velocidadFade = 2f;
    [Tooltip("Brillo suave de las lineas cuando la vasija esta vacia, para encontrarla en la oscuridad")]
    public float brilloVacio = 0.25f;

    private Renderer rend;
    private PlateVase pv;
    private MaterialPropertyBlock mpb;
    private int ultimo = -1;
    private float brillo;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        pv = GetComponent<PlateVase>();
        mpb = new MaterialPropertyBlock();
        Aplicar(0, 0f);
    }

    private void Update()
    {
        int n;
        if (pv != null) n = pv.sandLevel;
        else n = (PlateVase.HeldVase != null && PlateVase.HeldVase.vaseIndex == vaseIndex) ? PlateVase.HeldVase.sandLevel : 0;

        if (n != ultimo)
        {
            // la copia de la mano aparece ya prendida; la del piso hace el fade al llenarse
            brillo = (pv == null && ultimo == -1) ? 1f : 0f;
            ultimo = n;
        }
        if (brillo < 1f)
        {
            brillo = Mathf.MoveTowards(brillo, 1f, Time.deltaTime * velocidadFade);
            Aplicar(n, brillo);
        }
    }

    private void OnEnable()
    {
        ultimo = -1;
    }

    private void Aplicar(int n, float b)
    {
        if (rend == null) return;
        rend.GetPropertyBlock(mpb);
        if (lineas == null || lineas.Length == 0)
        {
            mpb.SetColor("_EmissionColor", Color.black);
        }
        else if (n <= 0)
        {
            var todas = lineas[lineas.Length - 1];
            if (todas != null) mpb.SetTexture("_EmissionMap", todas);
            mpb.SetColor("_EmissionColor", color * brilloVacio);
        }
        else
        {
            var t = lineas[Mathf.Clamp(n, 1, lineas.Length) - 1];
            if (t != null) mpb.SetTexture("_EmissionMap", t);
            mpb.SetColor("_EmissionColor", color * intensidad * b);
        }
        rend.SetPropertyBlock(mpb);
    }
}
