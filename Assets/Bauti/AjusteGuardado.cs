using UnityEngine;
using UnityEngine.UI;

// Guarda el valor de un slider de opciones (sensibilidad, volumen) para que
// lo que elegis en el menu de inicio se mantenga al arrancar el juego (y entre partidas).
[RequireComponent(typeof(Slider))]
public class AjusteGuardado : MonoBehaviour
{
    public string clave = "Sensibilidad";

    void Awake()
    {
        var s = GetComponent<Slider>();
        if (PlayerPrefs.HasKey(clave))
        {
            float v = Mathf.Clamp(PlayerPrefs.GetFloat(clave), s.minValue, s.maxValue);
            s.SetValueWithoutNotify(v);
            s.onValueChanged.Invoke(v);   // aplica el valor (en el juego llama a FPSController)
        }
        s.onValueChanged.AddListener(v => { PlayerPrefs.SetFloat(clave, v); PlayerPrefs.Save(); });
    }
}
