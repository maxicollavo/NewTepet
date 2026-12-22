using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Arma el sistema de idioma:
//  1) Llena Resources/IdiomaTabla.asset con los pares de imagenes ingles/espanol de Valen.
//  2) Recorre las escenas de la build y todos los prefabs, y le pone SpriteIdioma a cada objeto
//     que muestra una de esas imagenes, y BotonIdioma a los botones ENGLISH / ESPANOL.
//  3) Escribe Idioma_auditoria.txt (en la carpeta del proyecto) con todo lo que encontro:
//     imagenes sin version en espanol, textos escritos, y todas las imagenes usadas.
public static class ArmarIdioma
{
    const string Base = "Assets/Art/2D/";
    const string RutaTabla = "Assets/Resources/IdiomaTabla.asset";

    static readonly string[,] Pares =
    {
        {"Use WASD on the keyboard to move.png", "Usa las teclas WASD en el teclado para moverte.png"},
        {"UI MOVER LAS PIEZAS DEL TABLERO/Move the Pieces with WASD (UI).png", "UI MOVER LAS PIEZAS DEL TABLERO/Mover las Piezas con WASD (UI).png"},
        {"ENTREGA SALA 2/UI MOVER PIEZAS PUZZLE/MOVE THE PIECES WITH WASD.png", "ENTREGA SALA 2/UI MOVER PIEZAS PUZZLE/MOVER LAS PIEZAS CON WASD.png"},
        {"UI ROTAR Y CONFIRMAR/INGLES/ROTATE AND CONFIRM (sin fondo).png", "UI ROTAR Y CONFIRMAR/ESPAÑOL/ROTAR Y CONFIRMAR (sin fondo).png"},
        {"UI ROTAR Y CONFIRMAR/INGLES/ROTATE AND CONFIRM (con fondo).png", "UI ROTAR Y CONFIRMAR/ESPAÑOL/ROTAR Y CONFIRMAR (con fondo).png"},
        {"UI CONTROLES COLUMNAS/ROTATE y CHANGE SELECTION (Todo Junto).png", "UI CONTROLES COLUMNAS/ROTAR y CAMBIAR SELECCIÓN (Todo Junto).png"},
        {"UI CONTROLES COLUMNAS/CHANGE COLUMNS (Solo).png", "UI CONTROLES COLUMNAS/CAMBIAR COLUMNAS (Solo).png"},
        {"UI CONTROLES COLUMNAS/Q y E CHANGE COLUMNS (Todo Junto).png", "UI CONTROLES COLUMNAS/Q y E CAMBIAR COLUMAS (Todo Junto).png"},
        {"UI CONTROLES COLUMNAS/Q y E CHANGE COLUMNS (Todo Junto) 1.png", "UI CONTROLES COLUMNAS/Q y E CAMBIAR COLUMAS (Todo Junto).png"},
        {"UI CONTROLES COLUMNAS/A Y D (ROTAR)/A y D ROTATE (Juntos).png", "UI CONTROLES COLUMNAS/A Y D (ROTAR)/A y D ROTAR (Juntos).png"},
        {"UI CONTROLES COLUMNAS/A Y D (ROTAR)/Solo ROTATE.png", "UI CONTROLES COLUMNAS/A Y D (ROTAR)/Solo ROTAR.png"},
        {"UI CONTROLES COLUMNAS/W Y S (CAMBIAR SELECCION)/Solo CHANGE SELECTION.png", "UI CONTROLES COLUMNAS/W Y S (CAMBIAR SELECCION)/Solo CAMBIAR SELECCIÓN.png"},
        {"UI CONTROLES COLUMNAS/W Y S (CAMBIAR SELECCION)/W y S CHANGE SELECTION (Juntos).png", "UI CONTROLES COLUMNAS/W Y S (CAMBIAR SELECCION)/W y S CAMBIAR SELECCIÓN (Juntos).png"},
        {"ENTREGA SALA 2/UI BARRA ESPACIADORA NUEVO/SPACE BAR (letra sin bordes).png", "ENTREGA SALA 2/UI BARRA ESPACIADORA NUEVO/BARRA ESPACIADORA (letra sin bordes).png"},
        {"UI SPACE BAR/SPACE BAR (completo).png", "UI SPACE BAR/BARRA ESPACIADORA (completo).png"},
        {"UI SPACE BAR/SPACE BAR (solo texto).png", "UI SPACE BAR/BARRA ESPACIADORA (solo texto).png"},
        {"Solo CONFIRM.png", "UI SPACE CONFIRM/SPA/CONFIRMAR.png"},
        {"UI SPACE CONFIRM/ENG/CONFIRM.png", "UI SPACE CONFIRM/SPA/CONFIRMAR.png"},
        {"UI SPACE CONFIRM/ENG/SPACE BAR.png", "UI SPACE CONFIRM/SPA/BARRA ESPACIADORA.png"},
        {"UI SPACE CONFIRM/ENG/SPACE BAR CONFIRM.png", "UI SPACE CONFIRM/SPA/B. ESPACIADORA CONFIRMAR.png"},
        {"UI MENUS 20-4-25/USE POWERS/LEFT MOUSE CLICK.png", "UI MENUS 20-4-25/USE POWERS/CLICK IZQUIERDO.png"},
        {"UI MENUS 20-4-25/USE POWERS/USE POWER.png", "UI MENUS 20-4-25/USE POWERS/USAR PODER.png"},
        {"UI MENUS 20-4-25/USE POWERS/Todo Junto USE (Inglés).png", "UI MENUS 20-4-25/USE POWERS/Todo Junto USAR (Español).png"},
        {"Todo Junto USE (Inglés).png", "UI MENUS 20-4-25/USE POWERS/Todo Junto USAR (Español).png"},
        {"CHANGE POWERS TECLAS/USE POWER.png", "UI MENUS 20-4-25/USE POWERS/USAR PODER.png"},
        {"CHANGE POWERS TECLAS/CHANGE POWERS.png", "CHANGE POWERS TECLAS/CAMBIAR PODERES.png"},
        {"UI MENUS 20-4-25/CHANGE POWERS/CHANGE POWERS.png", "UI MENUS 20-4-25/CHANGE POWERS/CAMBIAR PODERES.png"},
        {"UI MENUS 20-4-25/CHANGE POWERS/MOUSE WHEEL.png", "UI MENUS 20-4-25/CHANGE POWERS/RUEDA DEL RATÓN.png"},
        {"UI MENUS 20-4-25/CHANGE POWERS/Todo Junto CHANGE (Inglés).png", "UI MENUS 20-4-25/CHANGE POWERS/Todo Junto CAMBIAR (Español).png"},
        {"CHANGE POWERS TECLAS/Todo Junto CHANGE TECLAS (Inglés).png", "CHANGE POWERS TECLAS/Todo Junto CAMBIAR TECLAS (Español).png"},
        {"botones/Start/Botón START.png", "botones/Botón INICIO.png"},
        {"UI MENUS 20-4-25/START/Botón START.png", "UI MENUS 20-4-25/START/Botón INICIO.png"},
        {"botones/Continuar/Botón CONTINUE.png", "botones/Continuar/Botón CONTINUAR.png"},
        {"UI MENUS 20-4-25/CONTINUE/Botón CONTINUE.png", "UI MENUS 20-4-25/CONTINUE/Botón CONTINUAR.png"},
        {"botones/CREDIT/Botón CREDITS.png", "botones/CREDIT/Botón CRÉDITOS.png"},
        {"UI MENUS 20-4-25/CREDITS/Botón CREDITS.png", "UI MENUS 20-4-25/CREDITS/Botón CRÉDITOS.png"},
        {"botones/Botón OPTIONS.png", "UI MENUS 20-4-25/OPTIONS/Botón OPCIONES.png"},
        {"UI MENUS 20-4-25/OPTIONS/Botón OPTIONS.png", "UI MENUS 20-4-25/OPTIONS/Botón OPCIONES.png"},
        {"EXIT GAME.png", "UI MENUS 20-4-25/EXIT GAME/SALIR DEL JUEGO.png"},
        {"UI MENUS 20-4-25/EXIT GAME/EXIT GAME.png", "UI MENUS 20-4-25/EXIT GAME/SALIR DEL JUEGO.png"},
        {"UI MENUS 20-4-25/OPTIONS/UI GO BACK (PAUSE).png", "UI MENUS 20-4-25/OPTIONS/UI VOLVER (PAUSA).png"},
        {"UIExit/UI GO BACK/UI GO BACK (PAUSE).png", "UIExit/UI GO BACK/UI VOLVER (PAUSA).png"},
        {"UIExit/UI ARE YOU SURE y YES-NO/ARE YOU SURE (EXIT MENU).png", "UIExit/UI ARE YOU SURE y YES-NO/ESTAS SEGURO (MENU SALIDA).png"},
        {"UIExit/UI ARE YOU SURE y YES-NO/TABLA YES.png", "UIExit/UI ARE YOU SURE y YES-NO/TABLA SI.png"},
        {"SENSITIVITY.png", "UI MENUS 20-4-25/OPTIONS/SLIDER/SENSIBILIDAD.png"},
        {"UI MENUS 20-4-25/OPTIONS/SLIDER/SENSIBILITY.png", "UI MENUS 20-4-25/OPTIONS/SLIDER/SENSIBILIDAD.png"},
        {"UI MENUS 20-4-25/OPTIONS/LANGUAGE/LANGUAGE.png", "UI MENUS 20-4-25/OPTIONS/LANGUAGE/IDIOMA.png"},
        // las que tiene que hacer Valen: van en Assets/Art/2D/ESPAÑOL FALTANTES/ con estos nombres
        {"VOLUME.png", "ESPAÑOL FALTANTES/VOLUMEN.png"},
        {"CHANGE POWERS TECLAS/CONTROLS (PAUSE).png", "ESPAÑOL FALTANTES/CONTROLES.png"},
        {"CHANGE POWERS TECLAS/TO MOVE.png", "ESPAÑOL FALTANTES/PARA MOVERTE.png"},
        {"botones/Botón RETURN TO MENU.png", "ESPAÑOL FALTANTES/VOLVER AL MENU.png"},
        {"Botón Go Back + Click Derecho.png", "ESPAÑOL FALTANTES/VOLVER + CLICK DERECHO.png"},
        {"UI CLICK AND HOLD/CLICK AND HOLD.png", "ESPAÑOL FALTANTES/CLICK Y MANTENE.png"},
        {"UI CLICK AND HOLD/HOLD R TO LOOK UP.png", "ESPAÑOL FALTANTES/MANTENE R PARA MIRAR ARRIBA.png"},
        {"CHANGE POWERS TECLAS/SOON!.png", "ESPAÑOL FALTANTES/PRONTO.png"},
        {"CHANGE POWERS TECLAS/CHANGE POWERS (GRIS).png", "ESPAÑOL FALTANTES/CAMBIAR PODERES (GRIS).png"},
        {"UI UX/BOTONES EXTRA NUEVOS/DEMO END/THE DEMO ENDS HERE!.png", "ESPAÑOL FALTANTES/LA DEMO TERMINA ACA.png"},
        {"UI UX/BOTONES EXTRA NUEVOS/DEMO END/THANK YOU FOR PLAYING!.png", "ESPAÑOL FALTANTES/GRACIAS POR JUGAR.png"},
        {"UI UX/BOTONES EXTRA NUEVOS/DEMO END/BY MUMMIFIED STUDIOS.png", "ESPAÑOL FALTANTES/POR MUMMIFIED STUDIOS.png"},
    };

    // imagenes en ingles que todavia no tienen version en espanol (hay que pedirselas a Valen)
    static readonly string[] SinEspanol =
    {
        "VOLUME.png",
        "botones/Botón RETURN TO MENU.png",
        "CHANGE POWERS TECLAS/CONTROLS (PAUSE).png",
        "CHANGE POWERS TECLAS/TO MOVE.png",
        "UI CLICK AND HOLD/HOLD R TO LOOK UP.png",
        "UI CLICK AND HOLD/CLICK AND HOLD.png",
        "CHANGE POWERS TECLAS/SOON!.png",
        "CHANGE POWERS TECLAS/CHANGE POWERS (GRIS).png",
        "Botón Go Back + Click Derecho.png",
        "UI UX/BOTONES EXTRA NUEVOS/DEMO END/THE DEMO ENDS HERE!.png",
        "UI UX/BOTONES EXTRA NUEVOS/DEMO END/THANK YOU FOR PLAYING!.png",
        "UI UX/BOTONES EXTRA NUEVOS/DEMO END/THE DEMO ENDS HERE! THANK YOU FOR PLAYING!.png",
        "UI UX/BOTONES EXTRA NUEVOS/DEMO END/BY MUMMIFIED STUDIOS.png",
    };

    static readonly string[] BotonesIngles = { Base + "Botón ENGLISH.png", Base + "botones/Botón ENGLISH.png", Base + "UI MENUS 20-4-25/OPTIONS/LANGUAGE/Botón INGLISH.png" };
    static readonly string[] BotonesEspanol = { Base + "UI MENUS 20-4-25/OPTIONS/LANGUAGE/Botón ESPAÑOL.png" };

    [MenuItem("Tepet/Idioma/Armar idioma (escenas + prefabs) %&2")]
    static void Armar() { Correr(true); }

    [MenuItem("Tepet/Idioma/Solo auditar (no cambia nada) %&1")]
    static void Auditar() { Correr(false); }

    [MenuItem("Tepet/Idioma/Probar en espanol _F12")]
    static void ProbarEs() { Idioma.Poner(Lengua.Espanol); Debug.Log("[Idioma] Espanol"); }

    [MenuItem("Tepet/Idioma/Probar en ingles _F11")]
    static void ProbarEn() { Idioma.Poner(Lengua.Ingles); Debug.Log("[Idioma] Ingles"); }

    // el grupo "Language" (botones ENGLISH / ESPANOL) estaba apagado en las 3 escenas: lo prende
    [MenuItem("Tepet/Idioma/Mostrar botones de idioma #F12")]
    static void MostrarBotones()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("[Idioma] Sali de Play primero."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var setup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            foreach (var bs in EditorBuildSettings.scenes)
            {
                if (!bs.enabled) continue;
                var sc = EditorSceneManager.OpenScene(bs.path, OpenSceneMode.Single);
                int n = 0;
                foreach (var r in sc.GetRootGameObjects())
                    foreach (var bi in r.GetComponentsInChildren<BotonIdioma>(true))
                    {
                        var grupo = bi.transform.parent;
                        if (grupo != null && !grupo.gameObject.activeSelf) { Undo.RecordObject(grupo.gameObject, "idioma"); grupo.gameObject.SetActive(true); n++; }
                        if (!bi.gameObject.activeSelf) { bi.gameObject.SetActive(true); n++; }
                    }
                if (n > 0) { EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); }
                Debug.Log("[Idioma] " + bs.path + ": prendidos " + n);
            }
        }
        finally { if (setup != null && setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup); }
    }

    static void Correr(bool escribir)
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning("[Idioma] Sali de Play primero."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var log = new StringBuilder();
        var usados = new SortedDictionary<string, List<string>>();
        log.AppendLine("AUDITORIA DE IDIOMA - " + System.DateTime.Now);
        log.AppendLine(escribir ? "Modo: ARMAR" : "Modo: SOLO AUDITAR");
        log.AppendLine();

        var tabla = ArmarTabla(log, escribir);
        if (tabla == null) return;

        var setup = EditorSceneManager.GetSceneManagerSetup();
        int total = 0;
        try
        {
            // prefabs primero (asi las instancias en escena ya lo traen)
            log.AppendLine("== PREFABS ==");
            var guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
            for (int i = 0; i < guids.Length; i++)
            {
                string p = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (i % 20 == 0) EditorUtility.DisplayProgressBar("Idioma", p, (float)i / guids.Length);
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (asset == null || !TieneAlgo(asset, tabla)) continue;
                if (escribir)
                {
                    var root = PrefabUtility.LoadPrefabContents(p);
                    int n = Procesar(root, tabla, true, p, log, usados, true);
                    if (n > 0) PrefabUtility.SaveAsPrefabAsset(root, p);
                    PrefabUtility.UnloadPrefabContents(root);
                    total += n;
                }
                else Procesar(asset, tabla, false, p, log, usados, true);
            }

            log.AppendLine();
            log.AppendLine("== ESCENAS DE LA BUILD ==");
            foreach (var bs in EditorBuildSettings.scenes)
            {
                if (!bs.enabled) continue;
                EditorUtility.DisplayProgressBar("Idioma", bs.path, 0.9f);
                var sc = EditorSceneManager.OpenScene(bs.path, OpenSceneMode.Single);
                int n = 0;
                foreach (var r in sc.GetRootGameObjects()) n += Procesar(r, tabla, escribir, bs.path, log, usados, false);
                if (escribir && n > 0) { EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); }
                log.AppendLine("  " + bs.path + ": " + n + " objetos nuevos con idioma");
                total += n;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            if (setup != null && setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
        }

        log.AppendLine();
        log.AppendLine("== TODAS LAS IMAGENES USADAS (escenas de build + prefabs) ==");
        foreach (var kv in usados)
        {
            string estado = EsPar(kv.Key) ? "[OK ES/EN]" : SinEspanol.Any(f => Base + f == kv.Key) ? "[FALTA ES]" : "[ ]";
            log.AppendLine(estado + " " + kv.Key + "   (" + kv.Value.Count + " usos)");
        }

        string archivo = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Idioma_auditoria.txt");
        File.WriteAllText(archivo, log.ToString());
        Debug.Log("[Idioma] Listo. Objetos con idioma agregados: " + total + ". Detalle en " + archivo);
    }

    static bool EsPar(string ruta)
    {
        for (int i = 0; i < Pares.GetLength(0); i++)
            if (Base + Pares[i, 0] == ruta || Base + Pares[i, 1] == ruta) return true;
        return false;
    }

    static Sprite[] Sprites(string p) =>
        AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().OrderBy(s => s.name).ToArray();

    static TablaIdioma ArmarTabla(StringBuilder log, bool escribir)
    {
        var tabla = AssetDatabase.LoadAssetAtPath<TablaIdioma>(RutaTabla);
        if (tabla == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            tabla = ScriptableObject.CreateInstance<TablaIdioma>();
            AssetDatabase.CreateAsset(tabla, RutaTabla);
        }
        tabla.sprites.Clear(); tabla.texturas.Clear();
        log.AppendLine("== PARES INGLES / ESPANOL ==");
        for (int i = 0; i < Pares.GetLength(0); i++)
        {
            string en = Base + Pares[i, 0], es = Base + Pares[i, 1];
            if (escribir) IgualarImportacion(en, es);
            var sEn = Sprites(en); var sEs = Sprites(es);
            var tEn = AssetDatabase.LoadAssetAtPath<Texture>(en); var tEs = AssetDatabase.LoadAssetAtPath<Texture>(es);
            if (tEn == null || tEs == null) { log.AppendLine("  NO ENCONTRADO (todavia): " + (tEn == null ? en : es)); continue; }
            tabla.texturas.Add(new TablaIdioma.ParTextura { en = tEn, es = tEs });
            if (sEn.Length == 0 || sEs.Length == 0) { log.AppendLine("  SIN SPRITE (falta importar como Sprite): " + (sEn.Length == 0 ? en : es)); continue; }
            if (sEn.Length == sEs.Length)
                for (int k = 0; k < sEn.Length; k++) tabla.sprites.Add(new TablaIdioma.ParSprite { en = sEn[k], es = sEs[k] });
            else
            {
                // la imagen en ingles esta cortada en varios sprites: todos pasan a la imagen entera en espanol
                var esMayor = sEs.OrderByDescending(x => x.rect.width * x.rect.height).First();
                foreach (var x in sEn) tabla.sprites.Add(new TablaIdioma.ParSprite { en = x, es = esMayor });
            }
        }
        log.AppendLine("  pares de sprites: " + tabla.sprites.Count + ", pares de texturas: " + tabla.texturas.Count);
        log.AppendLine();
        tabla.Invalidar();
        EditorUtility.SetDirty(tabla);
        AssetDatabase.SaveAssets();
        return tabla;
    }

    // las imagenes en espanol estaban importadas como textura comun: las paso a Sprite con la misma config que la de ingles
    static void IgualarImportacion(string en, string es)
    {
        var ie = AssetImporter.GetAtPath(en) as TextureImporter;
        var isp = AssetImporter.GetAtPath(es) as TextureImporter;
        if (ie == null || isp == null) return;
        if (isp.textureType == TextureImporterType.Sprite && isp.spriteImportMode != SpriteImportMode.None) return;
        isp.textureType = TextureImporterType.Sprite;
        isp.spriteImportMode = SpriteImportMode.Single;
        isp.spritePixelsPerUnit = ie.spritePixelsPerUnit;
        isp.mipmapEnabled = ie.mipmapEnabled;
        isp.alphaIsTransparency = ie.alphaIsTransparency;
        isp.maxTextureSize = ie.maxTextureSize;
        isp.textureCompression = ie.textureCompression;
        isp.filterMode = ie.filterMode;
        isp.sRGBTexture = ie.sRGBTexture;
        isp.SaveAndReimport();
    }

    static IEnumerable<Object> Imagenes(GameObject go)
    {
        var img = go.GetComponent<Image>(); if (img != null && img.sprite != null) yield return img.sprite;
        var sr = go.GetComponent<SpriteRenderer>(); if (sr != null && sr.sprite != null) yield return sr.sprite;
        var raw = go.GetComponent<RawImage>(); if (raw != null && raw.texture != null) yield return raw.texture;
        var sel = go.GetComponent<Selectable>();
        if (sel != null && sel.transition == Selectable.Transition.SpriteSwap)
        {
            var st = sel.spriteState;
            if (st.highlightedSprite) yield return st.highlightedSprite;
            if (st.pressedSprite) yield return st.pressedSprite;
            if (st.selectedSprite) yield return st.selectedSprite;
            if (st.disabledSprite) yield return st.disabledSprite;
        }
    }

    static bool TieneAlgo(GameObject root, TablaIdioma t)
    {
        foreach (var tr in root.GetComponentsInChildren<Transform>(true))
            foreach (var o in Imagenes(tr.gameObject))
            {
                string p = AssetDatabase.GetAssetPath(o);
                if (p.StartsWith(Base)) return true;
            }
        foreach (var _ in root.GetComponentsInChildren<TMPro.TMP_Text>(true)) return true;
        foreach (var _ in root.GetComponentsInChildren<Text>(true)) return true;
        return false;
    }

    static string Ruta(Transform t)
    {
        var s = t.name;
        while (t.parent != null) { t = t.parent; s = t.name + "/" + s; }
        return s;
    }

    static int Procesar(GameObject root, TablaIdioma t, bool escribir, string donde, StringBuilder log,
                        SortedDictionary<string, List<string>> usados, bool esPrefab)
    {
        int n = 0;
        foreach (var tr in root.GetComponentsInChildren<Transform>(true))
        {
            var go = tr.gameObject;
            // dentro de un prefab, los prefabs anidados se arreglan en su propio archivo
            if (esPrefab && go != root && PrefabUtility.IsPartOfPrefabInstance(go) && escribir) continue;

            bool necesita = false; Lengua? boton = null;
            foreach (var o in Imagenes(go))
            {
                string p = AssetDatabase.GetAssetPath(o);
                if (string.IsNullOrEmpty(p)) continue;
                if (!usados.TryGetValue(p, out var lista)) usados[p] = lista = new List<string>();
                lista.Add(donde + " :: " + Ruta(tr));
                if (o is Sprite s && t.Conoce(s)) necesita = true;
                if (o is Texture tx && t.Traducir(tx, true) != tx) necesita = true;
                if (BotonesIngles.Contains(p)) boton = Lengua.Ingles;
                if (BotonesEspanol.Contains(p)) boton = Lengua.Espanol;
                if (SinEspanol.Any(f => Base + f == p))
                    log.AppendLine("  FALTA ESPANOL: " + p.Substring(Base.Length) + "  en  " + donde + " :: " + Ruta(tr));
            }

            if (necesita && go.GetComponent<SpriteIdioma>() == null)
            {
                if (escribir) { Undo.AddComponent<SpriteIdioma>(go); }
                n++;
            }
            if (boton.HasValue)
            {
                var b = go.GetComponent<Button>();
                string info = b == null ? "sin Button" : ("Button con " + b.onClick.GetPersistentEventCount() + " eventos");
                if (b != null)
                    for (int k = 0; k < b.onClick.GetPersistentEventCount(); k++)
                        info += " [" + (b.onClick.GetPersistentTarget(k) ? b.onClick.GetPersistentTarget(k).name : "null") + "." + b.onClick.GetPersistentMethodName(k) + "]";
                log.AppendLine("  BOTON " + boton.Value + ": " + donde + " :: " + Ruta(tr) + " (" + info + ", activo=" + go.activeInHierarchy + ")");
                var bi = go.GetComponent<BotonIdioma>();
                if (bi == null) { if (escribir) bi = Undo.AddComponent<BotonIdioma>(go); n++; }
                if (bi != null && escribir) { bi.lengua = boton.Value; EditorUtility.SetDirty(bi); }
            }

            string texto = null;
            var tmp = go.GetComponent<TMPro.TMP_Text>(); if (tmp != null) texto = tmp.text;
            var ut = go.GetComponent<Text>(); if (ut != null) texto = ut.text;
            var tm = go.GetComponent<TextMesh>(); if (tm != null) texto = tm.text;
            if (!string.IsNullOrWhiteSpace(texto))
                log.AppendLine("  TEXTO ESCRITO" + (go.GetComponent<TextoIdioma>() ? " (ya traducido)" : "") + " (activo=" + go.activeInHierarchy +
                               "): \"" + texto.Replace("\n", " / ") + "\"  en  " + donde + " :: " + Ruta(tr));
        }
        return n;
    }
}