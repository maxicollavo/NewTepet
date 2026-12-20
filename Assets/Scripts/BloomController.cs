using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class BloomController : MonoBehaviour
{
    private Renderer rend;
    private MaterialPropertyBlock block;

    public float bloomValue;

    [Header("Bloom setting")]
    public int bloomTarget = 37;
    public int bloomNull = 0;
    public int bloomSpeed = 20;

    private bool active = false;

    // Piezas con material Lit (sin _Intense, ej. tablero del nivel 3): se apaga/prende la emision
    private bool usaEmisionLit;
    private Color[] emisionOriginal;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();

        var mats = rend.sharedMaterials;
        bool tieneIntense = false;
        foreach (var m in mats)
            if (m != null && m.HasProperty("_Intense")) tieneIntense = true;
        if (!tieneIntense)
        {
            emisionOriginal = new Color[mats.Length];
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] != null && mats[i].HasProperty("_EmissionColor"))
                {
                    emisionOriginal[i] = mats[i].GetColor("_EmissionColor");
                    usaEmisionLit = true;
                }
        }

        // Sincroniza el estado inicial con el bloomValue configurado en el Inspector
        active = bloomValue > bloomNull;
        UpdateBloom();
    }

    private void Update()
    {
        float target = active ? bloomTarget : bloomNull;

        bloomValue = Mathf.MoveTowards(
            bloomValue,
            target,
            Time.deltaTime * bloomSpeed
        );

        UpdateBloom();
    }

    public void ActiveBloom()
    {
        active = true;
        Debug.Log("Bloom activado");
    }

    public void DesactiveBloom()
    {
        active = false;
        Debug.Log("Bloom desactivado");
    }

    private void UpdateBloom()
    {
        if (usaEmisionLit)
        {
            float t = bloomTarget > 0 ? Mathf.Clamp01(bloomValue / bloomTarget) : 0f;
            for (int i = 0; i < emisionOriginal.Length; i++)
            {
                rend.GetPropertyBlock(block, i);
                block.SetColor("_EmissionColor", emisionOriginal[i] * t);
                rend.SetPropertyBlock(block, i);
            }
            return;
        }

        rend.GetPropertyBlock(block);
        block.SetFloat("_Intense", bloomValue);
        rend.SetPropertyBlock(block);
    }
}
