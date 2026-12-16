using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Feedback al ganar el puzzle del cocodrilo (lo llama BeetleLizardOnWin):
// temblor + los anillos se levantan de a uno y vuelven a su lugar.
// Hasta ese momento la mesa de los anillos no se puede usar.
public class AnillosDespiertan : MonoBehaviour
{
    public RingPuzzleManager ringManager;
    public Collider mesa;                    // collider de la Mesa Anillos (se prende al final)
    public float retrasoInicio = 2.5f;      // tiempo para que el jugador se de vuelta
    public float altura = 0.15f;
    public float subida = 0.7f;
    public float arriba = 0.6f;
    public float bajada = 0.5f;
    public float entreAnillos = 0.35f;

    [Header("Sonidos (nombre del clip en Resources/Sounds, vacio = sin sonido)")]
    public string sonidoTemblor = "";
    public float volumenTemblor = 0.4f;
    public string sonidoAnillo = "GiroAnillo2";
    public float volumenAnillo = 0.35f;

    bool hecho;

    void Start()
    {
        if (mesa) mesa.enabled = false;
    }

    public void Despertar()
    {
        if (hecho) return;
        hecho = true;
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        yield return new WaitForSeconds(retrasoInicio);

        var shake = FindObjectOfType<CameraShake>();
        if (shake) shake.TriggerShake(0.8f, 0.12f);
        if (!string.IsNullOrEmpty(sonidoTemblor)) AudioManager.Instance?.PlaySound(sonidoTemblor, volumenTemblor);
        yield return new WaitForSeconds(0.4f);

        // anillos ordenados de chico a grande (por indice)
        var anillos = new List<Ring>();
        if (ringManager)
        {
            var campo = typeof(RingPuzzleManager).GetField("rings", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var arr = campo?.GetValue(ringManager) as Ring[];
            if (arr != null) foreach (var r in arr) if (r) anillos.Add(r);
        }
        anillos.Sort((a, b) => a.ringIndex.CompareTo(b.ringIndex));

        foreach (var r in anillos)
        {
            StartCoroutine(Levantar(r));
            yield return new WaitForSeconds(entreAnillos);
        }
        yield return new WaitForSeconds(subida + arriba + bajada);
        if (mesa) mesa.enabled = true;
    }

    IEnumerator Levantar(Ring r)
    {
        // se mueve el padre, que es lo que rota el puzzle
        Transform t = r.transform.parent && r.transform.parent.name != "Nivel 4" ? r.transform.parent : r.transform;
        Vector3 inicio = t.localPosition;
        Vector3 arribaPos = inicio + t.parent.InverseTransformVector(Vector3.up * altura);
        if (!string.IsNullOrEmpty(sonidoAnillo)) AudioManager.Instance?.PlaySound(sonidoAnillo, volumenAnillo);

        float e = 0f;
        while (e < subida)
        {
            e += Time.deltaTime;
            float k = e / subida;
            // sube con un pequeno rebote al final
            float y = 1f - Mathf.Pow(1f - k, 3f) + Mathf.Sin(k * Mathf.PI) * 0.08f;
            t.localPosition = Vector3.LerpUnclamped(inicio, arribaPos, y);
            yield return null;
        }
        t.localPosition = arribaPos;

        yield return new WaitForSeconds(arriba);

        e = 0f;
        while (e < bajada)
        {
            e += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, e / bajada);
            t.localPosition = Vector3.Lerp(arribaPos, inicio, k);
            yield return null;
        }
        t.localPosition = inicio;
    }
}
