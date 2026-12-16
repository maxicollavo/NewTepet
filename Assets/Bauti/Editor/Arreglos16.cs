using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Text;
using System.Linq;

public static class Arreglos16
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static string Mats(Renderer r) => string.Join(", ", r.sharedMaterials.Select((m, i) => m ? $"[{i}]{m.name}<{m.shader.name}>" + (m.HasProperty("_EmissionColor") ? " em=" + m.GetColor("_EmissionColor") + (m.IsKeywordEnabled("_EMISSION") ? "ON" : "off") : "") : $"[{i}]NULL"));
    static void Props(Material m, StringBuilder sb)
    {
        if (!m) return;
        sb.AppendLine("  MAT " + m.name + " <" + m.shader.name + "> " + AssetDatabase.GetAssetPath(m));
        var s = m.shader;
        for (int i = 0; i < s.GetPropertyCount(); i++)
        {
            string n = s.GetPropertyName(i); var ty = s.GetPropertyType(i); string v = "";
            switch (ty)
            {
                case UnityEngine.Rendering.ShaderPropertyType.Texture: var tx = m.GetTexture(n); v = tx ? tx.name + " (" + AssetDatabase.GetAssetPath(tx) + ")" : "-"; break;
                case UnityEngine.Rendering.ShaderPropertyType.Color: v = m.GetColor(n).ToString(); break;
                case UnityEngine.Rendering.ShaderPropertyType.Float: case UnityEngine.Rendering.ShaderPropertyType.Range: v = m.GetFloat(n).ToString(); break;
                default: v = ty.ToString(); break;
            }
            sb.AppendLine("     " + n + " = " + v);
        }
    }

    [MenuItem("Tepet/aa Ver 16 (esfera audio anillos)")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var esf = Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (esf) foreach (var r in esf.GetComponentsInChildren<Renderer>(true)) { sb.AppendLine("R " + Ruta(r.transform)); foreach (var m in r.sharedMaterials) Props(m, sb); }
        sb.AppendLine("##### AUDIOSOURCES");
        foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"AS vol={a.volume:F2} loop={a.loop} awake={a.playOnAwake} 3d={a.spatialBlend:F1} max={a.maxDistance:F0} en={a.enabled} act={a.gameObject.activeInHierarchy} clip={(a.clip ? a.clip.name : "-")} :: {Ruta(a.transform)} pos={a.transform.position}");
        var mj = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x && x.GetType().Name == "MusicaJuego");
        if (mj) { var it = new SerializedObject(mj).GetIterator(); bool e = true; while (it.NextVisible(e)) { e = false; if (it.propertyType == SerializedPropertyType.Float) sb.AppendLine("MUSICA " + it.name + " = " + it.floatValue); } }
        sb.AppendLine("##### ANILLOS");
        foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!mb) continue; string tn = mb.GetType().Name;
            if (!(tn.Contains("Ring") || tn.Contains("Laser") || tn.Contains("Lvl4"))) continue;
            sb.AppendLine("COMP " + tn + " :: " + Ruta(mb.transform) + " act=" + mb.gameObject.activeInHierarchy);
            var it = new SerializedObject(mb).GetIterator(); bool enter = true;
            while (it.NextVisible(enter)) { enter = false; if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue) { var o = it.objectReferenceValue; var t = o is Component c ? c.transform : o is GameObject g ? g.transform : null; sb.AppendLine("   " + it.name + " -> " + (t ? Ruta(t) : o.name) + " (" + o.GetType().Name + ")"); } }
        }
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string p = Ruta(r.transform); string pl = p.ToLower();
            if ((pl.Contains("anillo") || pl.Contains("ring")) && (pl.Contains("esfera") || pl.Contains("sphere") || pl.Contains("centro") || pl.Contains("orb"))) sb.AppendLine("ANILLO-R " + p + " act=" + r.gameObject.activeInHierarchy + " pos=" + r.bounds.center + " :: " + Mats(r));
        }
        System.IO.File.WriteAllText("ver_16.txt", sb.ToString());
        Debug.Log("[16] ver_16.txt");
    }

    [MenuItem("Tepet/aa Arreglar 16 (outlines, laser, musica)")]
    static void Arreglar()
    {
        var amarillo = new Color(1f, 0.98f, 0.404f, 1f);
        int n = 0;
        foreach (var o in Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(o);
            var c = so.FindProperty("outlineColor"); var w = so.FindProperty("outlineWidth");
            bool cambio = false;
            if (c != null && c.colorValue != amarillo) { c.colorValue = amarillo; cambio = true; }
            if (w != null && !Mathf.Approximately(w.floatValue, 5f)) { w.floatValue = 5f; cambio = true; }
            if (cambio) { so.ApplyModifiedProperties(); n++; }
        }
        Debug.Log("[16] outlines unificados: " + n);

        // laser: portal y brillo apagados hasta que sale el laser
        var lvl4 = Object.FindObjectsByType<Lvl4_PuzzleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        var laser = lvl4 ? new SerializedObject(lvl4).FindProperty("laser").objectReferenceValue as GameObject : null;
        Renderer portal = null, baston = null;
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (r.name == "Cube" && r.transform.parent && r.transform.parent.name == "Baston Laser") portal = r;
            if (r.name == "Baston Laser") baston = r;
        }
        if (baston && laser)
        {
            var lv = baston.GetComponent<LaserVisuales>();
            if (!lv) lv = Undo.AddComponent<LaserVisuales>(baston.gameObject);
            lv.laser = laser; lv.portal = portal; lv.baston = baston;
            var n4 = GameObject.Find("Nivel 4"); if (n4) lv.salaAnillos = n4.transform;
            EditorUtility.SetDirty(lv);
            Debug.Log("[16] LaserVisuales puesto en " + Ruta(baston.transform) + " portal=" + (portal != null));
        }
        else Debug.LogWarning("[16] no encontre baston o laser");

        // musica: detalles y entrada mas bajos
        var mj = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x && x.GetType().Name == "MusicaJuego");
        if (mj)
        {
            var so = new SerializedObject(mj);
            var d = so.FindProperty("volumenDetalles"); if (d != null) d.floatValue = 0.05f;
            var i = so.FindProperty("volumenIntro"); if (i != null) i.floatValue = 0.22f;
            so.ApplyModifiedProperties();
            Debug.Log("[16] musica: detalles 0.05 intro 0.22");
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[16] listo");
    }
}
