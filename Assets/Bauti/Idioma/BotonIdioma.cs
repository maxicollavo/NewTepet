using UnityEngine;
using UnityEngine.UI;

// Va en los botones ENGLISH / ESPANOL de Opciones. Al tocarlo cambia el idioma.
// El boton del idioma elegido se ve normal y el otro mas apagado.
[DisallowMultipleComponent]
public class BotonIdioma : MonoBehaviour
{
    public Lengua lengua = Lengua.Ingles;
    [Range(0f, 1f)] public float alfaApagado = 0.45f;

    Button boton; Graphic grafico;

    void Awake()
    {
        boton = GetComponent<Button>();
        if (boton == null) boton = gameObject.AddComponent<Button>();
        grafico = GetComponent<Graphic>();
        boton.onClick.AddListener(() => Idioma.Poner(lengua));
    }

    void OnEnable() { Idioma.Cambio += Refrescar; Refrescar(); }
    void OnDisable() { Idioma.Cambio -= Refrescar; }

    void Refrescar()
    {
        if (grafico == null) return;
        var c = grafico.color;
        c.a = Idioma.Actual == lengua ? 1f : alfaApagado;
        grafico.color = c;
    }
}
