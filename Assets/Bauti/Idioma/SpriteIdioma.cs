using UnityEngine;
using UnityEngine.UI;

// Va en cada Image / SpriteRenderer / RawImage / boton que muestra una imagen con texto.
// Cambia la imagen a la version del idioma actual. Lo revisa cada frame (es solo comparar
// referencias), asi tambien agarra imagenes que cambia otro script o una animacion.
// Si la imagen nueva es mas ancha (ej. "Use WASD..." -> "Usa las teclas WASD..."),
// ajusta el ancho para que la letra no quede aplastada; la altura no se toca.
[DisallowMultipleComponent]
public class SpriteIdioma : MonoBehaviour
{
    Image img; SpriteRenderer sr; RawImage raw; Selectable sel;
    bool listo;
    // se acuerda de la imagen original en ingles de este objeto (algunas venian cortadas en partes)
    Sprite imgEn, imgEs, srEn, srEs;

    void Iniciar()
    {
        if (listo) return;
        img = GetComponent<Image>(); sr = GetComponent<SpriteRenderer>();
        raw = GetComponent<RawImage>(); sel = GetComponent<Selectable>();
        listo = true;
    }

    void OnEnable() { Iniciar(); Aplicar(); }
    void LateUpdate() { Aplicar(); }

    public void Aplicar()
    {
        var t = TablaIdioma.Instancia;
        if (t == null) return;
        Iniciar();
        bool es = Idioma.EsEspanol;

        if (img != null)
        {
            var a = img.sprite; var b = Elegir(t, a, es, ref imgEn, ref imgEs);
            if (b != a) { AjustarAncho(img.rectTransform, Aspecto(a), Aspecto(b), img.preserveAspect); img.sprite = b; }
        }
        if (sr != null)
        {
            var a = sr.sprite; var b = Elegir(t, a, es, ref srEn, ref srEs);
            if (b != a)
            {
                if (a != null && b != null && b.bounds.size.y > 0.0001f)
                    transform.localScale *= a.bounds.size.y / b.bounds.size.y;   // misma altura
                sr.sprite = b;
            }
        }
        if (raw != null)
        {
            var a = raw.texture; var b = t.Traducir(a, es);
            if (b != a) { AjustarAncho(raw.rectTransform, Aspecto(a), Aspecto(b), false); raw.texture = b; }
        }
        if (sel != null && sel.transition == Selectable.Transition.SpriteSwap)
        {
            var st = sel.spriteState; bool cambio = false;
            Sprite x;
            x = t.Traducir(st.highlightedSprite, es); if (x != st.highlightedSprite) { st.highlightedSprite = x; cambio = true; }
            x = t.Traducir(st.pressedSprite, es);     if (x != st.pressedSprite)     { st.pressedSprite = x; cambio = true; }
            x = t.Traducir(st.selectedSprite, es);    if (x != st.selectedSprite)    { st.selectedSprite = x; cambio = true; }
            x = t.Traducir(st.disabledSprite, es);    if (x != st.disabledSprite)    { st.disabledSprite = x; cambio = true; }
            if (cambio) sel.spriteState = st;
        }
    }

    static Sprite Elegir(TablaIdioma t, Sprite a, bool es, ref Sprite en, ref Sprite esp)
    {
        if (a == null) return a;
        if (es)
        {
            var b = t.Traducir(a, true);
            if (b != a) { en = a; esp = b; }
            return b;
        }
        if (a == esp && en != null) return en;
        return t.Traducir(a, false);
    }

    static float Aspecto(Sprite s) => (s == null || s.rect.height <= 0) ? 0 : s.rect.width / s.rect.height;
    static float Aspecto(Texture t) => (t == null || t.height <= 0) ? 0 : (float)t.width / t.height;

    static void AjustarAncho(RectTransform rt, float aspA, float aspB, bool preserve)
    {
        if (rt == null || aspA <= 0 || aspB <= 0) return;
        float k = aspB / aspA;
        if (Mathf.Abs(k - 1f) < 0.03f) return;
        if (preserve)
        {
            // con preserveAspect Unity achica la imagen dentro del rect: agrandamos el rect para mantener la altura
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rt.rect.width * k);
            return;
        }
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rt.rect.width * k);
    }
}
