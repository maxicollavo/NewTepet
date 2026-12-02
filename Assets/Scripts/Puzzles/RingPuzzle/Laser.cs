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

    // sonido gemas
    // Cuando el rayo empieza a tocar una gema suena un destello, y mientras la toca suena un aura en loop.
    readonly HashSet<GameObject> _gemasTocadas = new();
    readonly HashSet<GameObject> _gemasAntes = new();
    readonly Dictionary<GameObject, AudioSource> _auras = new();
    readonly Dictionary<GameObject, float> _ultimoDestello = new();
    AudioClip _clipDestello, _clipAura;
    float _inicio;

    // luz de gemas
    // Las gemas arrancan apagadas. La que toca el laser se prende entera con su color (y una luz chica alrededor).
    [Header("Gemas")]
    [SerializeField] float brilloGema = 4f;
    [SerializeField] float luzGema = 2f;
    [SerializeField] float velocidadGema = 3f;
    class Gema { public Material[] mats; public Color color; public Light luz; public float t; }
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
        Color color = Color.black;
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.materials)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                if (color.maxColorComponent < 0.05f)
                {
                    if (m.HasProperty("_EmissionColor") && m.GetColor("_EmissionColor").maxColorComponent > 0.05f) color = m.GetColor("_EmissionColor");
                    else if (m.HasProperty("_BaseColor")) color = m.GetColor("_BaseColor");
                    else if (m.HasProperty("_Color")) color = m.GetColor("_Color");
                }
                mats.Add(m);
            }
        if (mats.Count == 0) return;
        float max = Mathf.Max(color.maxColorComponent, 0.0001f);
        color = new Color(color.r / max, color.g / max, color.b / max);   // el tono, a brillo completo

        var luzGo = new GameObject("Luz gema");
        luzGo.transform.SetParent(go.transform, false);
        var luz = luzGo.AddComponent<Light>();
        luz.type = LightType.Point; luz.color = color; luz.range = 1.5f; luz.intensity = 0f; luz.shadows = LightShadows.None;

        var g = new Gema { mats = mats.ToArray(), color = color, luz = luz };
        _gemas[go] = g;
        AplicarGema(g);
    }

    void AplicarGema(Gema g)
    {
        foreach (var m in g.mats) if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", g.color * (brilloGema * g.t));
        if (g.luz) { g.luz.intensity = luzGema * g.t; g.luz.enabled = g.t > 0.01f; }
    }

    void ActualizarLuzGemas()
    {
        foreach (var kv in _gemas)
        {
            var g = kv.Value;
            float objetivo = _gemasTocadas.Contains(kv.Key) ? 1f : 0f;
            if (Mathf.Approximately(g.t, objetivo)) continue;
            g.t = Mathf.MoveTowards(g.t, objetivo, Time.deltaTime * velocidadGema);
            AplicarGema(g);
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
        bool cargando = Time.time - _inicio < 1f; // al cargar el nivel no suena el destello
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
}