using UnityEngine;

// Idioma del juego (ingles / espanol). Se guarda en PlayerPrefs.
// Todo lo que muestra texto escucha Idioma.Cambio y se actualiza solo.
public enum Lengua { Ingles = 0, Espanol = 1 }

public static class Idioma
{
    const string Clave = "tepet_idioma";
    static bool cargado;
    static Lengua actual;

    public static Lengua Actual
    {
        get
        {
            if (!cargado) { actual = (Lengua)PlayerPrefs.GetInt(Clave, 0); cargado = true; }
            return actual;
        }
    }

    public static bool EsEspanol => Actual == Lengua.Espanol;

    public static event System.Action Cambio;

    public static void Poner(Lengua l)
    {
        actual = l; cargado = true;
        PlayerPrefs.SetInt(Clave, (int)l);
        PlayerPrefs.Save();
        Cambio?.Invoke();
    }

    public static void PonerIngles() => Poner(Lengua.Ingles);
    public static void PonerEspanol() => Poner(Lengua.Espanol);
}
