using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [Header("Settings")]
    public LayerMask mirrorMask;
    public LayerMask winnerMask;
    private LineRenderer line;
    public float maxDistance = 128;
    public int maxBounces = 128;

    [SerializeField] private float surfaceOffset = 0.01f;

    [Header("State")]
    readonly List<Vector3> _linePoints = new();
    public bool hasWon { get; private set; }
    private int mirrorCounter;

    readonly HashSet<GameObject> _gemasTocadas = new();
    readonly HashSet<GameObject> _gemasAntes = new();
    readonly Dictionary<GameObject, AudioSource> _auras = new();
    readonly Dictionary<GameObject, float> _ultimoDestello = new();
    AudioClip _clipDestello, _clipAura;
    float _inicio;

    [Header("Gemas")]
    [SerializeField] float brilloGema = 3f;
    [Range(0f, 1f)][SerializeField] float gemaApagada = 0.15f;
    [SerializeField] float velocidadGema = 3f;
    class Gema { public Material[] mats; public Color[] colorOriginal; public Color color; public Light[] luces; public float[] intensidad; public ParticleSystem[] particulas; public float t; }
    readonly Dictionary<GameObject, Gema> _gemas = new();

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
    }

    private void Start()
    {
        _clipDestello = Resources.Load<AudioClip>("Sounds/Niveles/Destello gema");
        _clipAura = Resources.Load<AudioClip>("Sounds/Niveles/AuraGema");
        _inicio = Time.time;

        foreach (var c in FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (IsObjectMirror(c.gameObject)) PrepararGema(c.gameObject);
    }

    private void OnEnable()
    {
        NewEventManager.OnElevatorButtonPressed += DeactivateLaser;
    }

    private void OnDisable()
    {
        NewEventManager.OnElevatorButtonPressed -= DeactivateLaser;
    }

    private void DeactivateLaser()
    {
        this.gameObject.SetActive(false);
    }

    void PrepararGema(GameObject go)
    {
        if (_gemas.ContainsKey(go)) return;
        var mats = new List<Material>();
        var originales = new List<Color>();
        Color color = Color.black;
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.materials)
            {
                if (!m.HasProperty("_DiamondColor")) continue;
                var c = m.GetColor("_DiamondColor");
                if (color.maxColorComponent < 0.01f) color = c;
                mats.Add(m); originales.Add(c);
            }
        if (mats.Count == 0) return;
        float max = Mathf.Max(color.maxColorComponent, 0.0001f);
        color = new Color(color.r / max, color.g / max, color.b / max);

        var luces = new List<Light>(); var intensidades = new List<float>(); var particulas = new List<ParticleSystem>();
        Transform padre = go.transform.parent ? go.transform.parent : go.transform;
        foreach (var l in padre.GetComponentsInChildren<Light>(true)) { luces.Add(l); intensidades.Add(l.intensity); }
        foreach (var ps in padre.GetComponentsInChildren<ParticleSystem>(true)) particulas.Add(ps);

        var g = new Gema { mats = mats.ToArray(), colorOriginal = originales.ToArray(), color = color,
                           luces = luces.ToArray(), intensidad = intensidades.ToArray(), particulas = particulas.ToArray() };
        _gemas[go] = g;
        AplicarGema(g);
        foreach (var ps in g.particulas) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void AplicarGema(Gema g)
    {
        float k = Mathf.Lerp(gemaApagada, 1f, g.t);
        for (int i = 0; i < g.mats.Length; i++)
        {
            g.mats[i].SetColor("_DiamondColor", g.colorOriginal[i] * k);
            if (g.mats[i].HasProperty("_EmissionColorGEM")) g.mats[i].SetColor("_EmissionColorGEM", g.color * (brilloGema * g.t));
        }
        for (int i = 0; i < g.luces.Length; i++)
        {
            if (!g.luces[i]) continue;
            g.luces[i].intensity = g.intensidad[i] * g.t;
            g.luces[i].enabled = g.t > 0.01f;
        }
    }

    void ActualizarLuzGemas()
    {
        foreach (var kv in _gemas)
        {
            var g = kv.Value;
            float objetivo = _gemasTocadas.Contains(kv.Key) ? 1f : 0f;
            if (Mathf.Approximately(g.t, objetivo)) continue;
            bool estabaPrendida = g.t > 0.5f;
            g.t = Mathf.MoveTowards(g.t, objetivo, Time.deltaTime * velocidadGema);
            AplicarGema(g);
            bool prendida = g.t > 0.5f;
            if (prendida != estabaPrendida)
                foreach (var ps in g.particulas)
                    if (prendida) ps.Play(true); else ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void Update()
    {
        Physics.SyncTransforms();
        _gemasTocadas.Clear();

        mirrorCounter = 0;

        _linePoints.Clear();
        _linePoints.Add(transform.position);

        ShootLaser(transform.position, transform.forward, maxBounces);

        line.positionCount = _linePoints.Count;
        line.SetPositions(_linePoints.ToArray());

        ActualizarSonidoGemas();
        ActualizarLuzGemas();
    }

    void ActualizarSonidoGemas()
    {
        bool cargando = Time.time - _inicio < 1f;
        foreach (var gema in _gemasTocadas)
        {
            var aura = AuraDe(gema);
            if (aura == null) continue;
            if (!_gemasAntes.Contains(gema))
            {
                if (!aura.isPlaying) { aura.time = Random.Range(0f, aura.clip.length * 0.9f); aura.Play(); }
                _ultimoDestello.TryGetValue(gema, out float t);
                if (!cargando && _clipDestello != null && Time.time - t > 0.35f)
                {
                    aura.PlayOneShot(_clipDestello, 0.8f);
                    _ultimoDestello[gema] = Time.time;
                }
            }
        }
        foreach (var gema in _gemasAntes)
            if (!_gemasTocadas.Contains(gema) && _auras.TryGetValue(gema, out var a) && a != null) a.Stop();
        _gemasAntes.Clear();
        _gemasAntes.UnionWith(_gemasTocadas);
    }

    AudioSource AuraDe(GameObject gema)
    {
        if (_clipAura == null || gema == null) return null;
        if (_auras.TryGetValue(gema, out var a) && a != null) return a;
        a = gema.AddComponent<AudioSource>();
        a.clip = _clipAura; a.loop = true; a.playOnAwake = false; a.volume = 0.25f;
        a.spatialBlend = 1f; a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = 2f; a.maxDistance = 18f; a.dopplerLevel = 0f;
        _auras[gema] = a;
        return a;
    }

    void ShootLaser(Vector3 pos, Vector3 dir, int bounceLimit)
    {
        if (bounceLimit <= 0)
            return;

        dir = dir.normalized;

        int hitMask = mirrorMask.value | winnerMask.value;

        if (!Physics.Raycast(pos, dir, out RaycastHit hit, maxDistance, hitMask))
        {
            _linePoints.Add(pos + dir * maxDistance);
            return;
        }

        _linePoints.Add(hit.point);

        GameObject target = hit.collider.gameObject;

        if (IsObjectMirror(target))
        {
            mirrorCounter++;
            _gemasTocadas.Add(target);

            Vector3 reflectedDir = Vector3.Reflect(dir, hit.normal).normalized;
            Vector3 newStartPos = hit.point + reflectedDir * surfaceOffset;

            ShootLaser(newStartPos, reflectedDir, bounceLimit - 1);

            return;
        }

        if (IsObjectTargetWinner(target))
        {
            if (mirrorCounter == 3 && !hasWon)
            {
                hasWon = true;
                StartCoroutine(BrillarEsferaCentro(target)); // la esfera del medio se prende al ganar
            }

            return;
        }
    }

    bool IsObjectMirror(GameObject target)
    {
        return (mirrorMask.value & (1 << target.layer)) != 0;
    }

    bool IsObjectTargetWinner(GameObject target)
    {
        return (winnerMask.value & (1 << target.layer)) != 0;
    }
    [Header("Esfera del medio al ganar")]
    [SerializeField] Color brilloCentro = new Color(1f, 0.75f, 0.25f);
    [SerializeField] float intensidadCentro = 4f;

    System.Collections.IEnumerator BrillarEsferaCentro(GameObject target)
    {
        var rends = target.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0 && target.transform.parent) rends = target.transform.parent.GetComponentsInChildren<Renderer>();
        var mats = new System.Collections.Generic.List<Material>();
        foreach (var r in rends) if (!(r is LineRenderer) && !(r is ParticleSystemRenderer)) foreach (var m in r.materials) if (m && m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; mats.Add(m); }
        // particulas de la esfera (objeto "ParticleGem_Centro", hijo de la esfera, apagado hasta ganar)
        var parts = target.transform.Find("ParticleGem_Centro");
        if (parts == null && target.transform.parent) parts = target.transform.parent.Find("ParticleGem_Centro");
        if (parts != null)
        {
            parts.gameObject.SetActive(true);
            foreach (var p in parts.GetComponentsInChildren<ParticleSystem>(true)) p.Play();
        }

        var luz = new GameObject("LuzEsferaCentro").AddComponent<Light>();
        luz.transform.SetParent(target.transform, false);
        luz.type = LightType.Point; luz.color = brilloCentro; luz.range = 4f; luz.intensity = 0f;
        float t = 0f;
        while (true)
        {
            t += Time.deltaTime;
            float sube = Mathf.Clamp01(t / 1.5f);
            float k = sube * (0.85f + 0.15f * Mathf.Sin(t * 2.5f));
            foreach (var m in mats) m.SetColor("_EmissionColor", brilloCentro * intensidadCentro * k);
            luz.intensity = 3f * k;
            yield return null;
        }
    }
}
