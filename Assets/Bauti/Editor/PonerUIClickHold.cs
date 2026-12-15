using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class PonerUIClickHold
{
    const string Carpeta = "Assets/Art/2D/UI CLICK AND HOLD/";

    [MenuItem("Tepet/zz Poner UI Click and Hold y Hold R")]
    static void Poner()
    {
        var log = new System.Text.StringBuilder();
        var spClick = Sprite(Carpeta + "CLICK AND HOLD.png");
        var spR = Sprite(Carpeta + "HOLD R TO LOOK UP.png");

        // ---- jeroglificos: reemplaza "click izquierdo" por "click and hold"
        var jero = Raiz("tutorialJeroglificos");
        if (jero && spClick)
        {
            RectTransform refRt = null;
            foreach (var im in jero.GetComponentsInChildren<Image>(true))
            {
                string n = im.sprite ? im.sprite.name : "";
                if (n.Contains("MOUSE CLICKED") || n.Contains("LEFT MOUSE CLICK"))
                {
                    if (refRt == null || n.Contains("MOUSE CLICKED")) refRt = (RectTransform)im.transform;
                    Undo.RecordObject(im.gameObject, "UI"); im.gameObject.SetActive(false);
                    log.AppendLine("apagado " + im.name + " (" + n + ")");
                }
            }
            var vieja = jero.transform.Find("Click and Hold");
            if (vieja) Undo.DestroyObjectImmediate(vieja.gameObject);
            var go = Nueva("Click and Hold", jero.transform, spClick, 55f);
            var rt = (RectTransform)go.transform;
            if (refRt) { rt.anchorMin = refRt.anchorMin; rt.anchorMax = refRt.anchorMax; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = new Vector2(0f, refRt.anchoredPosition.y); }
            log.AppendLine("jeroglificos: puesto Click and Hold en " + rt.anchoredPosition);
        }
        else log.AppendLine("no encontre tutorialJeroglificos o el sprite");

        // ---- columnas nivel 3: Hold R to look up
        var cam3 = Object.FindObjectsByType<Lvl3_ColumnPuzzleCameraBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        var entradas = Object.FindObjectsByType<EnterColumnPuzzle>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        EnterColumnPuzzle ent3 = null;
        foreach (var e in entradas)
        {
            var c = new SerializedObject(e).FindProperty("CM_PuzzleCamera").objectReferenceValue as GameObject;
            if (cam3 && c && (c == cam3.gameObject || cam3.transform.IsChildOf(c.transform) || c.transform.IsChildOf(cam3.transform))) ent3 = e;
            log.AppendLine("EnterColumnPuzzle " + Ruta(e.transform) + " cam=" + (c ? c.name : "-"));
        }
        if (cam3 && ent3 == null)
        {   // por si la camara no es la misma: la entrada mas cercana
            ent3 = entradas.OrderBy(e => Vector3.Distance(e.transform.position, cam3.transform.position)).FirstOrDefault();
        }
        if (ent3 && spR)
        {
            var so = new SerializedObject(ent3);
            var p = so.FindProperty("ColumnUI");
            var ui = p.objectReferenceValue as GameObject;
            bool compartida = ui && entradas.Any(e => e != ent3 && new SerializedObject(e).FindProperty("ColumnUI").objectReferenceValue == ui);
            if (ui && compartida)
            {   // la UI la usa tambien el nivel 1: hago una copia solo para el nivel 3
                var copia = Object.Instantiate(ui, ui.transform.parent); copia.name = ui.name + " Nivel3"; copia.SetActive(false);
                Undo.RegisterCreatedObjectUndo(copia, "UI");
                p.objectReferenceValue = copia; so.ApplyModifiedProperties();
                ui = copia;
                log.AppendLine("ColumnUI compartida: hice copia " + copia.name);
            }
            if (ui)
            {
                var vieja = ui.transform.Find("Hold R");
                if (vieja) Undo.DestroyObjectImmediate(vieja.gameObject);
                var go = Nueva("Hold R", ui.transform, spR, 50f);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f); rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -40f);   // arriba al centro
                log.AppendLine("columnas nivel 3: Hold R en " + Ruta(ui.transform) + " (entrada " + Ruta(ent3.transform) + ")");
            }
        }
        else log.AppendLine("no encontre la entrada de columnas del nivel 3 o el sprite");

        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        System.IO.File.WriteAllText("ver_trazos.txt", log.ToString());
        Debug.Log("[UI] " + log);
    }

    static GameObject Nueva(string nombre, Transform padre, Sprite sp, float alto)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(go, "UI");
        go.transform.SetParent(padre, false);
        var img = go.GetComponent<Image>(); img.sprite = sp; img.preserveAspect = true; img.raycastTarget = false;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(alto * sp.rect.width / sp.rect.height, alto);
        return go;
    }

    static Sprite Sprite(string ruta)
    {
        var ti = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (ti && ti.textureType != TextureImporterType.Sprite)
        { ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }

    static GameObject Raiz(string n) =>
        Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(t => t.gameObject.scene.IsValid() && t.name == n)?.gameObject;

    static string Ruta(Transform t) { string p = t.name; var q = t.parent; while (q) { p = q.name + "/" + p; q = q.parent; } return p; }

    [MenuItem("Tepet/zz Ver tamanos de UI tutoriales")]
    static void VerTamanos()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (!t.gameObject.scene.IsValid() || t.parent != null || !t.name.StartsWith("tutorial")) continue;
            var cs = t.GetComponentInChildren<CanvasScaler>(true);
            sb.AppendLine("== " + t.name + (cs ? $" scaler={cs.uiScaleMode} ref={cs.referenceResolution}" : ""));
            foreach (var im in t.GetComponentsInChildren<Image>(true))
            {
                var rt = (RectTransform)im.transform;
                float alto = rt.rect.height * rt.lossyScale.y / (t.lossyScale.y == 0 ? 1 : t.lossyScale.y);
                sb.AppendLine($"   {(im.gameObject.activeSelf ? "on " : "off")} {im.name} sprite={(im.sprite ? im.sprite.name : "-")} size={rt.sizeDelta} scale={rt.localScale.x:F3} altoFinal={rt.rect.height * rt.localScale.y:F1} pos={rt.anchoredPosition} anchor={rt.anchorMin}");
            }
        }
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
    }

    // misma fila y escala que el resto de los controles de abajo
    [MenuItem("Tepet/zz Acomodar UI Click and Hold y Hold R")]
    static void Acomodar()
    {
        var jero = Raiz("tutorialJeroglificos");
        if (jero)
        {
            var c = jero.transform.Find("Click and Hold") as RectTransform;
            if (c) { Undo.RecordObject(c, "UI"); c.anchorMin = c.anchorMax = new Vector2(0.5f, 0.5f); c.pivot = new Vector2(0.5f, 0.5f);
                     c.sizeDelta = new Vector2(44f * 3823f / 359f, 44f); c.anchoredPosition = new Vector2(72f, -500.5f); }
            Undo.RecordObject(jero, "UI"); jero.SetActive(false);
        }
        var pil = Raiz("tutorialPilares Nivel3");
        if (pil)
        {
            var r = pil.transform.Find("Hold R") as RectTransform;
            if (r) { Undo.RecordObject(r, "UI"); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.45f); r.pivot = new Vector2(0.5f, 0.5f);
                     r.sizeDelta = new Vector2(44f * 2203f / 359f, 44f); r.anchoredPosition = new Vector2(-418f, -453f); }
            Undo.RecordObject(pil, "UI"); pil.SetActive(false);
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[UI] acomodadas");
    }

    [MenuItem("Tepet/zz Ver u ocultar UI columnas nivel 3")]
    static void VerPil() { var g = Raiz("tutorialPilares Nivel3"); if (g) g.SetActive(!g.activeSelf); UnityEditorInternal.InternalEditorUtility.RepaintAllViews(); }
}
