using UnityEngine;

// Para textos escritos (TextMeshPro, Text o TextMesh): se pone el texto en ingles y en espanol.
[DisallowMultipleComponent]
public class TextoIdioma : MonoBehaviour
{
    [TextArea(1, 6)] public string ingles;
    [TextArea(1, 6)] public string espanol;

    Component destino;

    void Awake()
    {
        destino = GetComponent<TMPro.TMP_Text>();
        if (destino == null) destino = GetComponent<UnityEngine.UI.Text>();
        if (destino == null) destino = GetComponent<TextMesh>();
    }

    void OnEnable() { Idioma.Cambio += Aplicar; Aplicar(); }
    void OnDisable() { Idioma.Cambio -= Aplicar; }

    public void Aplicar()
    {
        string s = Idioma.EsEspanol ? espanol : ingles;
        if (string.IsNullOrEmpty(s)) return;
        if (destino is TMPro.TMP_Text tmp) tmp.text = s;
        else if (destino is UnityEngine.UI.Text tx) tx.text = s;
        else if (destino is TextMesh tm) tm.text = s;
    }
}
