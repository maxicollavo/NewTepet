using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Pista para el boton escondido (nivel 1).
// Cuando el jugador tiene el boton a la vista (aunque sea de lejos), un escarabajo sale de una rendija,
// vuela hacia el jugador, revolotea frente a su cara y vuelve volando al boton: aterriza, camina y se mete
// en la ranura. El boton brilla un momento. Se repite hasta que el jugador lo aprieta.
public class GuiaEscarabajo : MonoBehaviour
{
    [Header("Referencias")]
    public Transform salida;               // rendija de donde sale
    public Transform destino;              // ranura del boton donde se mete
    public GameObject escarabajoPrefab;    // Escarabajo Jugador
    public Vector3 normalPared = Vector3.forward;
    public float profundidadRendija = 0.7f;  // cuanto se mete hacia adentro de la pared por la rendija
    public float ladoAterrizaje = -1f;       // -1 aterriza a la izquierda de la rendija, 1 a la derecha

    [Header("Cuando aparece")]
    public float distanciaMaxima = 30f;    // el jugador puede estar lejos
    public bool esperarControles = true;   // la primera vez sale cuando termina la intro y el jugador ya se puede mover
    public float esperaTrasControles = 1.2f;
    public bool exigirVerBoton = false;   // si esta activo, espera a que el boton este en pantalla
    public float esperaAlVerlo = 1.5f;
    public float repetirCada = 40f;

    [Header("Escarabajo")]
    public float tamanoEscarabajo = 0.45f; // metros (grande, para que se note)
    public float velocidadVuelo = 3.5f;
    public float velocidadCaminar = 0.35f;
    public float distanciaAlJugador = 1.6f; // donde revolotea frente al jugador
    public float tiempoRevoloteo = 1.4f;

    [Header("Alas (ajustar si se ven raras)")]
    public float aperturaCaparazon = 40f;
    public Vector3 ejeCaparazon = new Vector3(0, 0, 1);
    public float aleteoVelocidad = 55f;
    public float aleteoAngulo = 35f;
    public Vector3 ejeAla = new Vector3(0, 0, 1);

    [Header("Luz propia (apagada por defecto, para que se vea el escarabajo)")]
    public bool ponerLuz = false;
    public Color colorLuz = new Color(1f, 0.78f, 0.35f);
    public float intensidadLuz = 2.5f;
    public float rangoLuz = 1.8f;

    [Header("Feedback")]
    public bool brillarBotonAlFinal = false;
    public float brilloDuracion = 1.5f;
    public string sonidoVuelo = "";
    public string sonidoEntrar = "";

    private BoxCollider collBoton;
    private Outline outlineBoton;
    private Camera cam;
    private bool corriendo;
    private float vistoDesde = -1f;
    private float proxima;
    private FPSController fps;
    private float controlesDesde = -1f;

    private Transform esc;
    private List<Transform> patas = new List<Transform>(), alas = new List<Transform>();
    private Transform capIzq, capDer;
    private Dictionary<Transform, Quaternion> rotBase = new Dictionary<Transform, Quaternion>();

    private void Start()
    {
        collBoton = GetComponent<BoxCollider>();
        outlineBoton = GetComponent<Outline>();
    }

    private void Update()
    {
        if (corriendo || escarabajoPrefab == null || salida == null) return;
        if (collBoton != null && !collBoton.enabled) { enabled = false; return; }
        if (Time.time < proxima) return;
        if (fps == null) fps = FindFirstObjectByType<FPSController>();
        if (esperarControles)
        {
            // FPSController esta apagado durante la intro y las cinematicas
            if (fps == null || !fps.enabled) { controlesDesde = -1f; return; }
            if (controlesDesde < 0f) controlesDesde = Time.time;
            if (Time.time - controlesDesde < esperaTrasControles) return;
        }
        if (cam == null) cam = BuscarCamara();
        if (cam == null) return;

        Vector3 b = Destino();
        bool cerca = Vector3.Distance(cam.transform.position, b) <= distanciaMaxima;
        bool loVe = !exigirVerBoton || EnPantalla(b);
        if (cerca && loVe)
        {
            if (vistoDesde < 0f) vistoDesde = Time.time;
            if (Time.time - vistoDesde >= esperaAlVerlo)
            {
                StartCoroutine(Recorrido());
                proxima = Time.time + repetirCada;
                vistoDesde = -1f;
            }
        }
        else vistoDesde = -1f;
    }

    public void Probar() { if (!corriendo) StartCoroutine(Recorrido()); }

    private Camera BuscarCamara()
    {
        var fps = FindFirstObjectByType<FPSController>();
        Camera mejor = Camera.main;
        if (fps != null)
        {
            // la camara activa mas cercana al jugador
            float d = float.MaxValue;
            foreach (var c in Camera.allCameras)
            {
                float dd = Vector3.Distance(c.transform.position, fps.transform.position);
                if (c.isActiveAndEnabled && dd < d) { d = dd; mejor = c; }
            }
        }
        return mejor;
    }

    private Vector3 Destino() => destino != null ? destino.position : transform.position;

    private bool EnPantalla(Vector3 p)
    {
        Vector3 v = cam.WorldToViewportPoint(p);
        if (v.z <= 0f || v.x < 0.05f || v.x > 0.95f || v.y < 0.05f || v.y > 0.95f) return false;
        Vector3 desde = cam.transform.position;
        Vector3 hacia = p + normalPared.normalized * 0.1f;
        if (Physics.Linecast(desde, hacia, out var hit, ~0, QueryTriggerInteraction.Ignore))
            return hit.collider == collBoton || hit.transform.IsChildOf(transform);
        return true;
    }

    private IEnumerator Recorrido()
    {
        corriendo = true;
        if (cam == null) cam = BuscarCamara();
        Debug.Log("[Escarabajo] camara=" + (cam ? cam.name : "null") + " pos=" + (cam ? cam.transform.position.ToString() : "-"));
        Vector3 n = normalPared.normalized;
        Vector3 a = salida.position + n * 0.02f;
        Vector3 b = Destino() + n * 0.02f;

        CrearEscarabajo();
        float s = esc.localScale.x;

        // 1) asoma de la rendija y camina un poquito
        Vector3 dirPared = Vector3.ProjectOnPlane(b - a, n).normalized;
        Quaternion enPared = Quaternion.LookRotation(dirPared, n);
        float t = 0f;
        while (t < 0.7f)
        {
            t += Time.deltaTime; float k = Mathf.SmoothStep(0, 1, t / 0.7f);
            esc.position = a - n * 0.06f * (1 - k);
            esc.rotation = enPared;
            esc.localScale = Vector3.one * s * Mathf.Lerp(0.4f, 1f, k);
            Patas(Time.time * 20f, 1f);
            yield return null;
        }

        // 2) abre alas y vuela hacia el jugador
        if (!string.IsNullOrEmpty(sonidoVuelo) && AudioManager.Instance != null) AudioManager.Instance.PlaySound(sonidoVuelo);
        yield return Alas(true, 0.25f);
        Vector3 frente = FrenteJugador();
        yield return Volar(esc.position, frente, () => FrenteJugador(), 0.9f);

        // 3) revolotea frente a la cara
        t = 0f; Vector3 centro = FrenteJugador();
        while (t < tiempoRevoloteo)
        {
            t += Time.deltaTime;
            centro = Vector3.Lerp(centro, FrenteJugador(), Time.deltaTime * 3f);
            Vector3 off = new Vector3(Mathf.Sin(t * 5f) * 0.25f, Mathf.Sin(t * 9f) * 0.12f, Mathf.Cos(t * 5f) * 0.15f);
            esc.position = centro + cam.transform.rotation * off;
            esc.rotation = Quaternion.Slerp(esc.rotation, Quaternion.LookRotation(cam.transform.position - esc.position, Vector3.up), Time.deltaTime * 6f);
            Aleteo();
            yield return null;
        }

        // 4) vuelve volando al boton y aterriza al lado
        Vector3 ladoPared = Vector3.Cross(Vector3.up, n).normalized;
        Vector3 aterrizaje = b + ladoPared * ladoAterrizaje * 0.4f + Vector3.down * 0.05f;
        yield return Volar(esc.position, aterrizaje, null, 1.1f);
        esc.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(b - aterrizaje, n).normalized, n);
        esc.position = aterrizaje;
        yield return Alas(false, 0.25f);

        // 5) camina y se mete en la ranura
        float dist = Vector3.Distance(aterrizaje, b), rec = 0f;
        while (rec < dist)
        {
            rec += velocidadCaminar * Time.deltaTime;
            esc.position = Vector3.Lerp(aterrizaje, b, rec / dist);
            Patas(Time.time * 24f, 1f);
            yield return null;
        }
        // dobla la esquina de la rendija: pasa de la cara de la pared a la cara interna, mirando hacia adentro
        Vector3 caminando = Vector3.ProjectOnPlane(b - aterrizaje, n).normalized;
        if (caminando.sqrMagnitude < 0.01f) caminando = -ladoPared * ladoAterrizaje;
        Quaternion rotAntes = esc.rotation;
        Quaternion entrando = Quaternion.LookRotation(-n, -caminando);
        t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime; float k = Mathf.SmoothStep(0, 1, t / 0.35f);
            esc.rotation = Quaternion.Slerp(rotAntes, entrando, k);
            esc.position = b - n * 0.03f * k;
            Patas(Time.time * 24f, 1f);
            yield return null;
        }
        // entra de cabeza por la rendija, caminando
        Vector3 desde = esc.position;
        Vector3 adentro = b - n * profundidadRendija;
        float d2 = Vector3.Distance(desde, adentro), r2 = 0f;
        while (r2 < d2)
        {
            r2 += velocidadCaminar * 1.3f * Time.deltaTime;
            esc.position = Vector3.Lerp(desde, adentro, r2 / d2);
            Patas(Time.time * 24f, 1f);
            yield return null;
        }
        Destroy(esc.gameObject);
        if (!string.IsNullOrEmpty(sonidoEntrar) && AudioManager.Instance != null) AudioManager.Instance.PlaySound(sonidoEntrar);

        if (brillarBotonAlFinal && outlineBoton != null && collBoton != null && collBoton.enabled)
        {
            bool antes = outlineBoton.enabled;
            outlineBoton.enabled = true;
            yield return new WaitForSeconds(brilloDuracion);
            if (collBoton.enabled) outlineBoton.enabled = antes;
        }
        corriendo = false;
    }

    private Vector3 FrenteJugador()
    {
        var ct = cam.transform;
        return ct.position + ct.forward * distanciaAlJugador + ct.right * 0.25f - ct.up * 0.1f;
    }

    private IEnumerator Volar(Vector3 desde, Vector3 hasta, System.Func<Vector3> seguir, float alturaCurva)
    {
        float dist = Vector3.Distance(desde, hasta);
        float dur = Mathf.Max(0.6f, dist / velocidadVuelo);
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0, 1, t / dur);
            Vector3 fin = seguir != null ? seguir() : hasta;
            Vector3 p = Vector3.Lerp(desde, fin, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * alturaCurva
                        + new Vector3(Mathf.Sin(t * 13f), Mathf.Sin(t * 17f), 0) * 0.04f;
            Vector3 vel = p - esc.position;
            esc.position = p;
            if (vel.sqrMagnitude > 0.000001f)
                esc.rotation = Quaternion.Slerp(esc.rotation, Quaternion.LookRotation(vel.normalized, Vector3.up), Time.deltaTime * 8f);
            Aleteo();
            yield return null;
        }
    }

    private IEnumerator Alas(bool abrir, float dur)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur); if (!abrir) k = 1 - k;
            Caparazon(k);
            if (abrir) Aleteo();
            yield return null;
        }
        Caparazon(abrir ? 1 : 0);
        if (!abrir) foreach (var al in alas) al.localRotation = rotBase[al];
    }

    private void Caparazon(float k)
    {
        if (capIzq != null) capIzq.localRotation = rotBase[capIzq] * Quaternion.AngleAxis(aperturaCaparazon * k, ejeCaparazon);
        if (capDer != null) capDer.localRotation = rotBase[capDer] * Quaternion.AngleAxis(-aperturaCaparazon * k, ejeCaparazon);
    }

    private void Aleteo()
    {
        float ang = Mathf.Sin(Time.time * aleteoVelocidad) * aleteoAngulo;
        foreach (var al in alas)
        {
            float signo = al.name.Contains("Izq") ? 1f : -1f;
            al.localRotation = rotBase[al] * Quaternion.AngleAxis(ang * signo, ejeAla);
        }
        Patas(Time.time * 8f, 0.3f);
    }

    private void Patas(float fase, float amp)
    {
        foreach (var p in patas)
        {
            string nm = p.name;
            bool grupoA = (nm.Contains("Delantera") || nm.Contains("Trasera")) == nm.EndsWith("Der");
            float ang = Mathf.Sin(fase + (grupoA ? 0f : Mathf.PI)) * 16f * amp;
            p.localRotation = rotBase[p] * Quaternion.Euler(0f, ang, 0f);
        }
    }

    private void CrearEscarabajo()
    {
        var go = Instantiate(escarabajoPrefab);
        go.name = "EscarabajoGuia";
        foreach (var c in go.GetComponentsInChildren<Collider>()) c.enabled = false;
        esc = go.transform;
        patas.Clear(); alas.Clear(); rotBase.Clear(); capIzq = capDer = null;
        foreach (var t in go.GetComponentsInChildren<Transform>())
        {
            if (t.name.StartsWith("Pata_")) patas.Add(t);
            else if (t.name.StartsWith("Ala_")) alas.Add(t);
            else if (t.name == "Caparazon_Izq") capIzq = t;
            else if (t.name == "Caparazon_Der") capDer = t;
            rotBase[t] = t.localRotation;
        }
        esc.localScale = Vector3.one;
        Light luz = null;
        if (ponerLuz)
        {
            luz = new GameObject("LuzEscarabajo").AddComponent<Light>();
            luz.type = LightType.Point; luz.color = colorLuz; luz.intensity = intensidadLuz; luz.range = rangoLuz;
            luz.shadows = LightShadows.None;
        }
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length > 0)
        {
            Bounds bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds);
            float tam = Mathf.Max(bb.size.x, bb.size.y, bb.size.z);
            esc.localScale = Vector3.one * (tam > 0.00001f ? tamanoEscarabajo / tam : 1f);
        }
        if (luz != null) { luz.transform.SetParent(esc, false); luz.transform.localPosition = Vector3.zero; }
    }
}
