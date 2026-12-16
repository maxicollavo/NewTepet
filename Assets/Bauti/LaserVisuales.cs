using System.Collections.Generic;
using UnityEngine;

// Sala de los anillos: hasta que sale el laser (al ganar el escarabajo) quedan apagados
// el portal, el brillo del baston, las gemas de los anillos (con sus luces y particulas)
// y el brillo de los anillos. Cuando sale el laser se prenden de a poco.
// Usa MaterialPropertyBlock: no toca los materiales, asi se pueden seguir editando.
public class LaserVisuales : MonoBehaviour
{
    public GameObject laser;
    public Renderer portal;
    public Renderer baston;
    public Transform salaAnillos;      // "Nivel 4": de aca saca gemas y anillos
    public float duracion = 1.5f;
    [Range(0f, 1f)] public float gemaApagada = 0.15f;

    class Item { public Renderer r; public int idx; public string prop; public Color original; }
    readonly List<Item> items = new();
    readonly List<Light> luces = new();
    readonly List<ParticleSystem> particulas = new();
    Vector3 escalaPortal = Vector3.one;
    float t;
    bool prendido, terminado;
    MaterialPropertyBlock mpb;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
        if (portal) escalaPortal = portal.transform.localScale;
        if (baston) Agregar(baston, "_EmissionColor");
        if (salaAnillos)
            foreach (var r in salaAnillos.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i]; if (!m) continue;
                    if (m.HasProperty("_DiamondColor"))
                    {
                        items.Add(new Item { r = r, idx = i, prop = "_DiamondColor", original = m.GetColor("_DiamondColor") });
                        var padre = r.transform.parent ? r.transform.parent : r.transform;
                        luces.AddRange(padre.GetComponentsInChildren<Light>(true));
                        particulas.AddRange(padre.GetComponentsInChildren<ParticleSystem>(true));
                    }
                    else if (m.name.StartsWith("Anillos") && m.HasProperty("_EmissionColor")) items.Add(new Item { r = r, idx = i, prop = "_EmissionColor", original = m.GetColor("_EmissionColor") });
                    else if (m.HasProperty("_EmissiveColor")) items.Add(new Item { r = r, idx = i, prop = "_EmissiveColor", original = m.GetColor("_EmissiveColor") });
                }
            }
    }

    void Agregar(Renderer r, string prop)
    {
        var mats = r.sharedMaterials;
        for (int i = 0; i < mats.Length; i++)
            if (mats[i] && mats[i].HasProperty(prop)) items.Add(new Item { r = r, idx = i, prop = prop, original = mats[i].GetColor(prop) });
    }

    void Start()
    {
        foreach (var ps in particulas) if (ps) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        Aplicar(0f);
    }

    void Update()
    {
        if (terminado) return;
        if (!prendido && laser && laser.activeInHierarchy) { prendido = true; StartCoroutine(SonidoLaser()); }
        if (!prendido) { foreach (var l in luces) if (l) l.enabled = false; return; }
        t = Mathf.Min(1f, t + Time.deltaTime / duracion);
        Aplicar(Mathf.SmoothStep(0f, 1f, t));
        if (t >= 1f) Terminar();
    }

    [Header("Sonido al prenderse")]
    public float volumenCarga = 0.5f;
    public float volumenDisparo = 0.7f;
    public float volumenZumbido = 0.15f;

    // carga -> disparo -> zumbido constante mientras el laser esta prendido
    System.Collections.IEnumerator SonidoLaser()
    {
        AudioManager.Instance?.PlaySound("Lights_myedit_ai_sfx_0525211230-St.L", volumenCarga);
        yield return new WaitForSeconds(0.5f);
        AudioManager.Instance?.PlaySound("Sonido Seco Magia", volumenDisparo);
        var clip = Resources.Load<AudioClip>("Sounds/Laser");
        if (clip && baston)
        {
            var a = baston.gameObject.AddComponent<AudioSource>();
            a.clip = clip; a.loop = true; a.playOnAwake = false;
            a.spatialBlend = 0.8f; a.maxDistance = 25f; a.volume = 0f;
            a.Play();
            float e = 0f;
            while (e < 1.5f) { e += Time.deltaTime; a.volume = volumenZumbido * (e / 1.5f); yield return null; }
            a.volume = volumenZumbido;
        }
    }

    void Aplicar(float k)
    {
        if (portal)
        {
            portal.enabled = k > 0.001f;
            portal.transform.localScale = escalaPortal * Mathf.Max(k, 0.001f);
        }
        foreach (var it in items)
        {
            if (!it.r) continue;
            float f = it.prop == "_DiamondColor" ? Mathf.Lerp(gemaApagada, 1f, k) : k;
            it.r.GetPropertyBlock(mpb, it.idx);
            mpb.SetColor(it.prop, it.original * f);
            it.r.SetPropertyBlock(mpb, it.idx);
        }
        if (k <= 0f) foreach (var l in luces) if (l) l.enabled = false;
    }

    // al terminar se sacan los property blocks: de aca en mas mandan los materiales
    // (y el Laser maneja las gemas, que es lo que ya hacia)
    void Terminar()
    {
        terminado = true;
        foreach (var it in items) if (it.r) it.r.SetPropertyBlock(null, it.idx);
        if (portal) { portal.enabled = true; portal.transform.localScale = escalaPortal; }
    }
}
