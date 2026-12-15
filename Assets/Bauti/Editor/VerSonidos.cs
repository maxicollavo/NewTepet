using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public static class VerSonidos
{
    static string Ruta(Transform t) { string p = t.name; var q = t.parent; while (q) { p = q.name + "/" + p; q = q.parent; } return p; }

    [MenuItem("Tepet/zz Ver sonidos de la escena")]
    static void Ver()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string clip = a.clip ? a.clip.name + " (" + AssetDatabase.GetAssetPath(a.clip) + ")" : "-";
            sb.AppendLine($"{(a.isPlaying ? "SUENA t=" + a.time.ToString("F1") + " " : "")}{(a.playOnAwake ? "AWAKE" : "     ")} {(a.gameObject.activeInHierarchy ? "act" : "OFF")} {(a.enabled ? "" : "deshab ")}loop={a.loop} vol={a.volume:F2} 3D={a.spatialBlend:F1} max={a.maxDistance:F0} roll={a.rolloffMode} | {Ruta(a.transform)} | {clip}");
        }

        sb.AppendLine("\n=== ANIMATORS: estado por defecto con eventos de animacion ===");
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var ctrl = an.runtimeAnimatorController as AnimatorController;
            if (!ctrl) continue;
            foreach (var layer in ctrl.layers)
            {
                var st = layer.stateMachine.defaultState;
                if (st == null) continue;
                var c = st.motion as AnimationClip;
                if (!c) continue;
                var evs = AnimationUtility.GetAnimationEvents(c);
                if (evs.Length == 0) continue;
                string lista = string.Join(", ", System.Array.ConvertAll(evs, e => e.functionName + "@" + e.time.ToString("F2")));
                sb.AppendLine($"{(an.gameObject.activeInHierarchy ? "act" : "OFF")} | {Ruta(an.transform)} | default={st.name} clip={c.name} | {lista}");
            }
        }

        sb.AppendLine("\n=== TODOS los clips con evento DoorSound (en controllers de la escena) ===");
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!an.runtimeAnimatorController) continue;
            foreach (var c in an.runtimeAnimatorController.animationClips)
                foreach (var e in AnimationUtility.GetAnimationEvents(c))
                    if (e.functionName.ToLower().Contains("sound") || e.functionName.ToLower().Contains("sonido"))
                        sb.AppendLine($"{Ruta(an.transform)} | clip={c.name} | {e.functionName}@{e.time:F2}");
        }

        sb.AppendLine("\n=== TIMELINES ===");
        foreach (var d in Object.FindObjectsByType<PlayableDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var ta = d.playableAsset as TimelineAsset;
            string audios = "";
            if (ta)
                foreach (var tr in ta.GetOutputTracks())
                    if (tr is AudioTrack)
                        foreach (var cl in tr.GetClips()) { var ac = (cl.asset as AudioPlayableAsset)?.clip; audios += cl.displayName + "@" + cl.start.ToString("F1") + "+" + cl.duration.ToString("F1") + "s(len " + (ac ? ac.length.ToString("F1") : "?") + " loop=" + ((cl.asset as AudioPlayableAsset)?.loop) + ") "; }
            sb.AppendLine($"{(d.playOnAwake ? "AWAKE" : "     ")} {(d.gameObject.activeInHierarchy ? "act" : "OFF")} | {Ruta(d.transform)} | {(ta ? ta.name : "-")} | audio: {audios}");
        }

        System.IO.File.WriteAllText("ver_sonidos.txt", sb.ToString());
        Debug.Log("[Sonidos] ver_sonidos.txt");
    }

    // Loops 3D con rolloff Logaritmico nunca se apagan del todo (pasado maxDistance quedan sonando bajito en todo el mapa).
    [MenuItem("Tepet/zz Arreglar distancia de loops")]
    static void Arreglar()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!a.loop || a.spatialBlend < 0.5f || a.rolloffMode == AudioRolloffMode.Linear) continue;
            string n = Ruta(a.transform);
            float min = 1f, max;
            if (n.Contains("SonidoCascada")) { min = 2f; max = 14f; }
            else if (n.Contains("antorcha")) { min = 1f; max = 7f; }
            else if (n.Contains("Luz de Tubo")) { min = 0.5f; max = 4f; }
            else continue;
            Undo.RecordObject(a, "Arreglar loop");
            a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = min; a.maxDistance = max;
            EditorUtility.SetDirty(a);
            sb.AppendLine($"{n} -> Linear {min}-{max}");
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        System.IO.File.WriteAllText("ver_sonidos.txt", sb.ToString());
        Debug.Log("[Sonidos] loops arreglados\n" + sb);
    }

    [MenuItem("Tepet/zz Ver propiedades gemas")]
    static void VerPropsGema()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var nombre in new[] { "Gema Verde", "Gema Rosa", "Gema Rojo", "Moneda Diamante" })
        {
            var guids = AssetDatabase.FindAssets(nombre + " t:Material");
            foreach (var g in guids)
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
                if (!m || m.name != nombre) continue;
                sb.AppendLine($"== {m.name} ({AssetDatabase.GUIDToAssetPath(g)}) shader={m.shader.name}");
                for (int i = 0; i < m.shader.GetPropertyCount(); i++)
                {
                    string pn = m.shader.GetPropertyName(i); var t = m.shader.GetPropertyType(i); string v = "";
                    if (t == UnityEngine.Rendering.ShaderPropertyType.Color) v = m.GetColor(pn).ToString();
                    else if (t == UnityEngine.Rendering.ShaderPropertyType.Float || t == UnityEngine.Rendering.ShaderPropertyType.Range) v = m.GetFloat(pn).ToString("F3");
                    sb.AppendLine($"   {pn} {t} {v}  [{m.shader.GetPropertyDescription(i)}]");
                }
            }
        }
        System.IO.File.WriteAllText("ver_gemas.txt", sb.ToString());
        Debug.Log("[Gemas] ver_gemas.txt");
    }

    [MenuItem("Tepet/zz Ver cubo del laser")]
    static void VerCuboLaser()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var l in Object.FindObjectsByType<Laser>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var lr = l.GetComponent<LineRenderer>();
            sb.AppendLine($"LASER {Ruta(l.transform)} pos={l.transform.position} fwd={l.transform.forward} mat={(lr && lr.sharedMaterial ? lr.sharedMaterial.name + " / " + lr.sharedMaterial.shader.name : "-")} start={(lr ? lr.startColor.ToString() : "")} w={(lr ? lr.startWidth : 0)}");
            if (lr && lr.sharedMaterial)
                for (int i = 0; i < lr.sharedMaterial.shader.GetPropertyCount(); i++)
                    if (lr.sharedMaterial.shader.GetPropertyType(i) == UnityEngine.Rendering.ShaderPropertyType.Color)
                        sb.AppendLine($"   {lr.sharedMaterial.shader.GetPropertyName(i)} = {lr.sharedMaterial.GetColor(lr.sharedMaterial.shader.GetPropertyName(i))}");
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                float d = Vector3.Distance(r.bounds.center, l.transform.position);
                if (d > 3f) continue;
                var mf = r.GetComponent<MeshFilter>();
                string mats = string.Join(",", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name : "NULL"));
                sb.AppendLine($"  d={d:F2} {(r.gameObject.activeInHierarchy ? "act" : "OFF")} {Ruta(r.transform)} mesh={(mf && mf.sharedMesh ? mf.sharedMesh.name : "-")} mats={mats} pos={r.transform.position} rot={r.transform.eulerAngles} scale={r.transform.lossyScale} bounds={r.bounds.size} col={(r.GetComponent<Collider>() ? r.GetComponent<Collider>().GetType().Name : "-")}");
            }
        }
        System.IO.File.WriteAllText("ver_gemas.txt", sb.ToString());
        Debug.Log("[Laser] ver_gemas.txt");
    }

    [MenuItem("Tepet/zz Poner portal al laser")]
    static void PonerPortal()
    {
        var sh = Shader.Find("Tepet/PortalLaser");
        if (!sh) { Debug.LogError("No encuentro el shader Tepet/PortalLaser"); return; }
        const string ruta = "Assets/Bauti/PortalLaser.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (!mat) { mat = new Material(sh) { name = "PortalLaser" }; AssetDatabase.CreateAsset(mat, ruta); }
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "Cube" && r.transform.parent && r.transform.parent.name == "Baston Laser")
            {
                Undo.RecordObject(r, "Portal laser");
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                EditorUtility.SetDirty(r);
                Debug.Log("[Portal] puesto en " + Ruta(r.transform));
                Selection.activeObject = r.gameObject;
            }
        AssetDatabase.SaveAssets();
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
    }

    [MenuItem("Tepet/zz Ver nodos de trazado")]
    static void VerNodos()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var t in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!t || t.GetType().Name != "Tracker") continue;
            var so = new SerializedObject(t);
            int mask = so.FindProperty("nodeLayerMask").intValue;
            var lista = so.FindProperty("actionNodes");
            sb.AppendLine($"TRACKER {Ruta(t.transform)} act={t.gameObject.activeInHierarchy} mask={mask} nodos={lista.arraySize}");
            int mostrados = 0;
            for (int i = 0; i < lista.arraySize && mostrados < 3; i++)
            {
                var n = lista.GetArrayElementAtIndex(i).objectReferenceValue as MonoBehaviour;
                if (!n) { sb.AppendLine("   (nodo null)"); continue; }
                mostrados++;
                var mr = new SerializedObject(n).FindProperty("nodeMesh")?.objectReferenceValue as MeshRenderer;
                string mats = mr ? string.Join(",", System.Array.ConvertAll(mr.sharedMaterials, m => m ? m.name + "[" + m.shader.name + (m.shader.isSupported ? "" : " NO-SOPORTADO") + "] q=" + m.renderQueue : "NULL")) : "-";
                var col = n.GetComponent<Collider>();
                sb.AppendLine($"   nodo {n.name} act={n.gameObject.activeInHierarchy} layer={n.gameObject.layer} enMask={((mask >> n.gameObject.layer) & 1)} col={(col ? col.enabled.ToString() : "-")} mesh={(mr ? Ruta(mr.transform) : "-")} meshAct={(mr ? mr.gameObject.activeInHierarchy : false)} rendEnabled={(mr ? mr.enabled : false)} mats={mats}");
            }
        }
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Trazos] ver_trazos.txt");
    }

    [MenuItem("Tepet/zz Buscar escarabajos")]
    static void BuscarEscarabajos()
    {
        var sb = new System.Text.StringBuilder();
        string[] claves = { "escarab", "scarab", "beetle", "scarb" };
        bool Tiene(string x) { x = (x ?? "").ToLower(); foreach (var k in claves) if (x.Contains(k)) return true; return false; }
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string info = "";
            foreach (var m in r.sharedMaterials)
            {
                if (!m) continue;
                string tex = m.mainTexture ? m.mainTexture.name : "";
                if (Tiene(m.name) || Tiene(tex)) info += m.name + "(tex " + tex + ") ";
            }
            if (info != "" || Tiene(r.name))
                sb.AppendLine($"{(r.gameObject.activeInHierarchy ? "act" : "OFF")} {r.GetType().Name} {Ruta(r.transform)} pos={r.transform.position} | {info}");
        }
        foreach (var d in Object.FindObjectsByType<UnityEngine.Rendering.Universal.DecalProjector>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (d.material && (Tiene(d.material.name) || (d.material.mainTexture && Tiene(d.material.mainTexture.name)) || Tiene(d.name)))
                sb.AppendLine($"{(d.gameObject.activeInHierarchy ? "act" : "OFF")} DECAL {Ruta(d.transform)} pos={d.transform.position} mat={d.material.name}");
        foreach (var im in Object.FindObjectsByType<UnityEngine.UI.Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (im.sprite && Tiene(im.sprite.name) || Tiene(im.name))
                sb.AppendLine($"{(im.gameObject.activeInHierarchy ? "act" : "OFF")} UI {Ruta(im.transform)} sprite={(im.sprite ? im.sprite.name : "-")}");
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Escarabajos] ver_trazos.txt");
    }

    [MenuItem("Tepet/zz Ver config de luces URP")]
    static void VerURP()
    {
        var sb = new System.Text.StringBuilder();
        var rp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
        var q = QualitySettings.renderPipeline;
        sb.AppendLine("default=" + (rp ? AssetDatabase.GetAssetPath(rp) : "-") + " quality=" + (q ? AssetDatabase.GetAssetPath(q) : "-") + " nivel=" + QualitySettings.names[QualitySettings.GetQualityLevel()]);
        var urp = (q ? q : rp) as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (urp)
        {
            var so = new SerializedObject(urp);
            foreach (var n in new[] { "m_AdditionalLightsRenderingMode", "m_AdditionalLightsPerObjectLimit", "m_AdditionalLightShadowsSupported", "m_ShadowDistance", "m_ShadowCascadeCount", "m_Cascade2Split", "m_Cascade4Split", "m_AdditionalLightsShadowmapResolution", "m_MainLightRenderingMode", "m_SoftShadowsSupported", "m_ShadowDepthBias", "m_ShadowNormalBias" })
            {
                var pr = so.FindProperty(n);
                sb.AppendLine($"  {n} = {(pr == null ? "?" : pr.propertyType == SerializedPropertyType.Float ? pr.floatValue.ToString() : pr.propertyType == SerializedPropertyType.Boolean ? pr.boolValue.ToString() : pr.propertyType == SerializedPropertyType.Vector3 ? pr.vector3Value.ToString() : pr.intValue.ToString())}");
            }
            var rl = so.FindProperty("m_RendererDataList");
            for (int i = 0; i < rl.arraySize; i++)
            {
                var rd = rl.GetArrayElementAtIndex(i).objectReferenceValue;
                if (!rd) continue;
                var rso = new SerializedObject(rd);
                var rm = rso.FindProperty("m_RenderingMode");
                sb.AppendLine($"  renderer {i}: {AssetDatabase.GetAssetPath(rd)} renderingMode={(rm != null ? rm.intValue.ToString() : "?")} (0=Forward,1=Deferred,2=Forward+)");
            }
        }
        // luces cerca de la camara de la escena
        var cam = SceneView.lastActiveSceneView ? SceneView.lastActiveSceneView.camera : null;
        int count = 0;
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional) { sb.AppendLine($"DIR {Ruta(l.transform)} int={l.intensity} shadows={l.shadows}"); continue; }
            count++;
        }
        sb.AppendLine("luces puntuales/spot activas en la escena: " + count);
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[URP] ver_trazos.txt");
    }

    [MenuItem("Tepet/zz Pasar render a Forward+")]
    static void ForwardPlus()
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        var rl = new SerializedObject(urp).FindProperty("m_RendererDataList");
        for (int i = 0; i < rl.arraySize; i++)
        {
            var rd = rl.GetArrayElementAtIndex(i).objectReferenceValue;
            if (!rd) continue;
            var so = new SerializedObject(rd);
            so.FindProperty("m_RenderingMode").intValue = 2; // Forward+
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(rd);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[URP] renderer en Forward+");
    }

    [MenuItem("Tepet/zz Ver bordes de jeroglificos")]
    static void VerBordes()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var tm in Object.FindObjectsByType<TrackerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine("== " + Ruta(tm.transform));
            Transform raiz = tm.transform.parent ? tm.transform.parent : tm.transform;
            foreach (var r in raiz.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                string mats = string.Join(", ", System.Array.ConvertAll(r.sharedMaterials, m => m ? m.name + "[" + m.shader.name + "]" : "NULL"));
                sb.AppendLine($"   {(r.gameObject.activeInHierarchy ? "act" : "OFF")}{(r.enabled ? "" : " deshab")} {Ruta(r.transform).Replace(Ruta(raiz) + "/", "")} | {mats}");
            }
        }
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Bordes] ver_trazos.txt");
    }

    [MenuItem("Tepet/zz Poner borde dorado a Bastones")]
    static void BordeBastones()
    {
        Material gold = null;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "CirculoFigure" && r.sharedMaterials.Length > 0 && r.sharedMaterials[0] && r.sharedMaterials[0].name == "Gold") { gold = r.sharedMaterials[0]; break; }
        if (!gold) { Debug.LogError("No encontre el material Gold"); return; }
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.name == "BastonesFigure")
            {
                var ms = r.sharedMaterials;
                Debug.Log("[Bastones] antes: " + ms[0].name + " -> Gold (" + Ruta(r.transform) + ")");
                Undo.RecordObject(r, "Borde dorado");
                ms[0] = gold; r.sharedMaterials = ms;
                EditorUtility.SetDirty(r);
            }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
    }

    // apaga en los timelines el audio de la tapa levitando (el sonido de rocas del arranque)
    [MenuItem("Tepet/zz Sacar sonido de rocas del inicio")]
    static void SacarRocasInicio()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var d in Object.FindObjectsByType<PlayableDirector>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var ta = d.playableAsset as TimelineAsset;
            if (!ta) continue;
            foreach (var tr in ta.GetOutputTracks())
            {
                if (!(tr is AudioTrack)) continue;
                foreach (var cl in tr.GetClips())
                {
                    var ac = (cl.asset as AudioPlayableAsset)?.clip;
                    string n = (ac ? ac.name : cl.displayName).ToLower();
                    if (n.Contains("levitacion") || n.Contains("roca"))
                    {
                        Undo.RecordObject(tr, "Mute");
                        tr.muted = true;
                        EditorUtility.SetDirty(tr); EditorUtility.SetDirty(ta);
                        sb.AppendLine($"muteado track '{tr.name}' de {ta.name} ({Ruta(d.transform)}) clip={n}");
                        break;
                    }
                }
            }
        }
        AssetDatabase.SaveAssets();
        System.IO.File.WriteAllText("ver_trazos.txt", sb.Length > 0 ? sb.ToString() : "nada muteado");
        Debug.Log("[Rocas] " + sb);
    }

    // ambiente: saca el de pajaros de la esfinge y deja el drone de los anillos como fondo de todo el juego, bajito
    [MenuItem("Tepet/zz Arreglar ambiente del juego")]
    static void ArreglarAmbiente()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(a.transform);
            if (r.EndsWith("Sala SUBTERRANEA/Sonido ambiente"))
            {
                Undo.RecordObject(a, "Ambiente"); a.enabled = false; a.playOnAwake = false; EditorUtility.SetDirty(a);
                sb.AppendLine("apagado: " + r);
            }
            if (r.EndsWith("Anillos/AmbienteAnillos") || r == "AmbienteGlobal")
            {
                Undo.SetTransformParent(a.transform, null, "Ambiente");
                a.gameObject.name = "AmbienteGlobal";
                Undo.RecordObject(a, "Ambiente");
                a.spatialBlend = 0f; a.volume = 0.15f; a.loop = true; a.playOnAwake = true; a.enabled = true;
                a.gameObject.SetActive(true);
                EditorUtility.SetDirty(a);
                sb.AppendLine("global: " + r + " -> AmbienteGlobal 2D vol 0.15");
            }
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Ambiente] " + sb);
    }

    [MenuItem("Tepet/zz Poner musica del juego")]
    static void PonerMusica()
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/TepetAmbiente.ogg");
        if (!clip) { Debug.LogError("No encuentro Assets/Audio/Musica/TepetAmbiente.ogg"); return; }
        var imp = AssetImporter.GetAtPath("Assets/Audio/Musica/TepetAmbiente.ogg") as AudioImporter;
        if (imp) { var st = imp.defaultSampleSettings; st.loadType = AudioClipLoadType.Streaming; imp.defaultSampleSettings = st; imp.SaveAndReimport(); }
        var go = GameObject.Find("MusicaJuego");
        if (!go) { go = new GameObject("MusicaJuego"); Undo.RegisterCreatedObjectUndo(go, "Musica"); }
        var mj = go.GetComponent<MusicaJuego>(); if (!mj) mj = Undo.AddComponent<MusicaJuego>(go);
        var intro = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/TepetIntro.ogg");
        var so = new SerializedObject(mj); so.FindProperty("musica").objectReferenceValue = clip; if (intro) so.FindProperty("intro").objectReferenceValue = intro;
        so.FindProperty("volumen").floatValue = 0.26f; so.FindProperty("volumenDetalles").floatValue = 0.12f;
        var dets = new System.Collections.Generic.List<AudioClip>();
        foreach (var g in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio/Musica/Detalles" })) dets.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g)));
        var pd = so.FindProperty("detalles"); pd.arraySize = dets.Count; for (int i = 0; i < dets.Count; i++) pd.GetArrayElementAtIndex(i).objectReferenceValue = dets[i];
        so.ApplyModifiedProperties();
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (a.name == "AmbienteGlobal") { Undo.RecordObject(a, "Musica"); a.volume = 0.12f; EditorUtility.SetDirty(a); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        var chk = new SerializedObject(mj); Debug.Log("[Musica] puesta detalles=" + chk.FindProperty("detalles").arraySize + " intro=" + chk.FindProperty("intro").objectReferenceValue + " musica=" + chk.FindProperty("musica").objectReferenceValue);
    }

    [MenuItem("Tepet/zz Quien usa el sonido del ascensor")]
    static void QuienAscensor()
    {
        var sb = new System.Text.StringBuilder();
        AudioSource src = null;
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (a.clip && a.clip.name == "Ascensor bajando") { src = a; sb.AppendLine("fuente: " + Ruta(a.transform)); foreach (var c in a.GetComponents<Component>()) sb.AppendLine("   comp: " + c.GetType().Name); }
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!mb) continue;
            var so = new SerializedObject(mb); var it = so.GetIterator();
            while (it.NextVisible(true))
                if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue != null && src != null &&
                    (it.objectReferenceValue == src || it.objectReferenceValue == src.gameObject || (it.objectReferenceValue is AudioClip ac && ac.name == "Ascensor bajando")))
                    sb.AppendLine($"ref: {mb.GetType().Name} en {Ruta(mb.transform)} campo {it.propertyPath}");
        }
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (an.runtimeAnimatorController)
                foreach (var c in an.runtimeAnimatorController.animationClips)
                    foreach (var e in AnimationUtility.GetAnimationEvents(c))
                        sb.AppendLine($"evento: {Ruta(an.transform)} clip={c.name} {e.functionName}({e.stringParameter})@{e.time:F2}");
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
    }

    [MenuItem("Tepet/zz Sacar sonido de ascensor del inicio")]
    static void SacarAscensorInicio()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(a.transform);
            bool asc = a.clip && a.clip.name == "Ascensor bajando";
            bool amb = r.EndsWith("Sala SUBTERRANEA/Sonido ambiente");
            if (!asc && !amb) continue;
            Undo.RecordObject(a, "Sonido"); a.enabled = false; a.playOnAwake = false; EditorUtility.SetDirty(a);
            foreach (var mb in a.GetComponents<MonoBehaviour>())
                if (mb && mb.GetType().Name == "SonidoNivel") { Undo.RecordObject(mb, "Sonido"); mb.enabled = false; EditorUtility.SetDirty(mb); }
            sb.AppendLine("apagado: " + r);
        }
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
        Debug.Log("[Ascensor] " + sb);
    }

    [MenuItem("Tepet/zz Ver que mueve los brazos")]
    static void VerBrazos()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!mb) continue;
            string n = mb.GetType().Name;
            if (n == "PyramidAnimations" || n == "BrazoVivo" || n == "HandsManager" || n == "HieroglyficArmHandler" || n == "AnimacionesPyramid" || n == "HeadBobbing")
                sb.AppendLine($"{n} en {Ruta(mb.transform)} act={mb.gameObject.activeInHierarchy} enabled={mb.enabled}");
        }
        foreach (var an in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(an.transform);
            if (r.Contains("Arm") || r.Contains("Brazo") || r.Contains("Camera/")) sb.AppendLine($"Animator en {r} ctrl={(an.runtimeAnimatorController ? an.runtimeAnimatorController.name : "-")} enabled={an.enabled}");
        }
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
    }

    [MenuItem("Tepet/zz Probar entrar y salir del dial")]
    static void ProbarDial()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Solo en Play"); return; }
        var dm = DialManager.Instance;
        var tipo = typeof(DialManager);
        bool dentro = (bool)tipo.GetField("_onPuzzle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(dm);
        string m = dentro ? "ExitDialMethod" : "EnterDialMethod";
        tipo.GetMethod(m, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(dm, null);
        Debug.Log("[Dial] " + m);
    }

    [MenuItem("Tepet/zz Ver rotacion de brazos")]
    static void RotBrazos()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
            if (t.gameObject.scene.IsValid() && (t.name == "RightArm" || t.name == "LeftArm"))
                sb.AppendLine($"{Time.time:F2} {Ruta(t)} localEuler={t.localEulerAngles}");
        System.IO.File.AppendAllText("ver_brazos.txt", sb.ToString());
    }

    [MenuItem("Tepet/aa Ver sala 4")]
    static void VerSala4()
    {
        var sb = new System.Text.StringBuilder();
        var raiz = GameObject.Find("Sala 4");
        if (!raiz) { foreach (var t in Resources.FindObjectsOfTypeAll<Transform>()) if (t.gameObject.scene.IsValid() && t.parent == null && t.name == "Sala 4") raiz = t.gameObject; }
        void Rec(Transform t, int d)
        {
            if (d > 4) return;
            var comps = new System.Collections.Generic.List<string>();
            foreach (var c in t.GetComponents<Component>()) { if (c == null) { comps.Add("MISSING"); continue; } var n = c.GetType().Name; if (n != "Transform" && n != "MeshFilter" && n != "MeshRenderer") comps.Add(n + ((c is Behaviour b && !b.enabled) ? "(off)" : "")); }
            if (comps.Count > 0 || d < 2) sb.AppendLine(new string(' ', d * 2) + (t.gameObject.activeSelf ? "" : "[OFF] ") + t.name + "  {" + string.Join(", ", comps) + "}");
            foreach (Transform c in t) Rec(c, d + 1);
        }
        if (raiz) Rec(raiz.transform, 0); else sb.AppendLine("no hay Sala 4");
        System.IO.File.WriteAllText("ver_trazos.txt", sb.ToString());
    }
}
