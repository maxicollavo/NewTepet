using System.Collections.Generic;
using UnityEngine;

// Pares ingles <-> espanol de las imagenes con texto (las hizo Valen en los dos idiomas).
// La arma el menu Tepet/Idioma/Armar idioma. Vive en Resources/IdiomaTabla.asset.
public class TablaIdioma : ScriptableObject
{
    [System.Serializable] public class ParSprite { public Sprite en; public Sprite es; }
    [System.Serializable] public class ParTextura { public Texture en; public Texture es; }

    public List<ParSprite> sprites = new List<ParSprite>();
    public List<ParTextura> texturas = new List<ParTextura>();

    static TablaIdioma inst;
    Dictionary<Sprite, Sprite> enAes, esAen;
    Dictionary<Texture, Texture> tEnAes, tEsAen;

    public static TablaIdioma Instancia
    {
        get
        {
            if (inst == null) inst = Resources.Load<TablaIdioma>("IdiomaTabla");
            return inst;
        }
    }

    void Armar()
    {
        enAes = new Dictionary<Sprite, Sprite>(); esAen = new Dictionary<Sprite, Sprite>();
        foreach (var p in sprites)
        {
            if (p == null || p.en == null || p.es == null) continue;
            enAes[p.en] = p.es;
            if (!esAen.ContainsKey(p.es)) esAen[p.es] = p.en;
        }
        tEnAes = new Dictionary<Texture, Texture>(); tEsAen = new Dictionary<Texture, Texture>();
        foreach (var p in texturas)
        {
            if (p == null || p.en == null || p.es == null) continue;
            tEnAes[p.en] = p.es;
            if (!tEsAen.ContainsKey(p.es)) tEsAen[p.es] = p.en;
        }
    }

    void OnEnable() { enAes = null; }
    public void Invalidar() { enAes = null; }

    public Sprite Traducir(Sprite s, bool espanol)
    {
        if (s == null) return s;
        if (enAes == null) Armar();
        Sprite r;
        if (espanol) return enAes.TryGetValue(s, out r) ? r : s;
        return esAen.TryGetValue(s, out r) ? r : s;
    }

    public Texture Traducir(Texture t, bool espanol)
    {
        if (t == null) return t;
        if (enAes == null) Armar();
        Texture r;
        if (espanol) return tEnAes.TryGetValue(t, out r) ? r : t;
        return tEsAen.TryGetValue(t, out r) ? r : t;
    }

    public bool Conoce(Sprite s)
    {
        if (s == null) return false;
        if (enAes == null) Armar();
        return enAes.ContainsKey(s) || esAen.ContainsKey(s);
    }
}
