using System.Collections;
using UnityEngine;

// Musica de fondo de todo el juego.
// - Arranca despues de la intro con un fade.
// - Suena una vuelta (96 s) y hace una pausa de silencio (solo queda el ambiente), y vuelve.
// - Se baja sola en los momentos importantes (puzzle resuelto, ascensor/esfinge) para que peguen mas.
public class MusicaJuego : MonoBehaviour
{
    public static MusicaJuego Instance;

    [SerializeField] private AudioClip intro;               // arranque con trompetas, va con la cinematica del sarcofago
    [Range(0f, 1f)] [SerializeField] private float volumenIntro = 0.4f;
    [SerializeField] private AudioClip musica;
    [Range(0f, 1f)] [SerializeField] private float volumen = 0.26f;
    [SerializeField] private float retrasoInicio = 14f;     // lo que dura la intro
    [SerializeField] private float fade = 4f;
    [SerializeField] private Vector2 silencioEntreVueltas = new Vector2(25f, 45f);
    [Header("Detalles de vida (sonidos sueltos cada tanto)")]
    [SerializeField] private AudioClip[] detalles;
    [Range(0f, 1f)] [SerializeField] private float volumenDetalles = 0.12f;
    [SerializeField] private Vector2 cadaCuanto = new Vector2(25f, 60f);
    [Header("Bajadas")]
    [Range(0f, 1f)] [SerializeField] private float volumenAlBajar = 0.3f;
    [SerializeField] private float segundosAscensor = 35f;   // bajando a la esfinge: silencio total

    private AudioSource src;
    private AudioSource srcIntro;
    private AudioSource srcDetalle;
    private int ultimoDetalle = -1;
    private float nivel;          // 0..1 por los fades
    private float objetivo;
    private float bajadaHasta;    // musica baja (puzzle resuelto)
    private float silencioHasta;  // musica apagada (ascensor)

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        src = gameObject.AddComponent<AudioSource>();
        src.clip = musica;
        src.loop = false;
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.volume = 0f;

        srcIntro = gameObject.AddComponent<AudioSource>();
        srcIntro.playOnAwake = false;
        srcIntro.loop = false;
        srcIntro.spatialBlend = 0f;

        srcDetalle = gameObject.AddComponent<AudioSource>();
        srcDetalle.playOnAwake = false;
        srcDetalle.spatialBlend = 0f;
    }

    private void OnEnable() { NewEventManager.OnElevatorButtonPressed += AlAscensor; }
    private void OnDisable() { NewEventManager.OnElevatorButtonPressed -= AlAscensor; }

    private void Start()
    {
        if (intro != null) { srcIntro.clip = intro; srcIntro.volume = volumenIntro; srcIntro.Play(); }
        if (musica != null) StartCoroutine(Ciclo());
        if (detalles != null && detalles.Length > 0) StartCoroutine(Detalles());
    }

    private IEnumerator Ciclo()
    {
        yield return new WaitForSeconds(retrasoInicio);
        while (true)
        {
            src.Play();
            objetivo = 1f;
            yield return new WaitForSeconds(Mathf.Max(0f, musica.length - fade));
            objetivo = 0f;                                   // fade out al final de la vuelta
            yield return new WaitForSeconds(fade);
            src.Stop();
            yield return new WaitForSeconds(Random.Range(silencioEntreVueltas.x, silencioEntreVueltas.y));
        }
    }

    // cada tanto suena algo distinto (viento, arena, piedra, gong, ney lejano...) desde un costado al azar
    private IEnumerator Detalles()
    {
        yield return new WaitForSeconds(retrasoInicio + 15f);
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(cadaCuanto.x, cadaCuanto.y));
            if (Time.time < silencioHasta || Time.time < bajadaHasta) continue;
            int i = Random.Range(0, detalles.Length);
            if (detalles.Length > 1 && i == ultimoDetalle) i = (i + 1) % detalles.Length;
            ultimoDetalle = i;
            if (detalles[i] == null) continue;
            srcDetalle.panStereo = Random.Range(-0.7f, 0.7f);
            srcDetalle.pitch = Random.Range(0.92f, 1.06f);
            srcDetalle.PlayOneShot(detalles[i], volumenDetalles);
        }
    }

    private void Update()
    {
        nivel = Mathf.MoveTowards(nivel, objetivo, Time.deltaTime / fade);
        float extra = 1f;
        if (Time.time < silencioHasta) extra = 0f;
        else if (Time.time < bajadaHasta) extra = volumenAlBajar;
        float actual = src.volume;
        float deseado = volumen * nivel * extra;
        src.volume = Mathf.MoveTowards(actual, deseado, Time.deltaTime * volumen / 1.5f);
    }

    private void AlAscensor() { Silenciar(segundosAscensor); }

    // Para llamar desde cualquier lado: baja la musica unos segundos (p. ej. al resolver un puzzle)
    public static void Bajar(float segundos)
    {
        if (Instance) Instance.bajadaHasta = Mathf.Max(Instance.bajadaHasta, Time.time + segundos);
    }

    public static void Silenciar(float segundos)
    {
        if (Instance) Instance.silencioHasta = Mathf.Max(Instance.silencioHasta, Time.time + segundos);
    }
}
