using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;

public static class VerVarios
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static string Mats(Renderer r) => string.Join(", ", r.sharedMaterials.Select((m, i) => m ? $"[{i}]{m.name}<{m.shader.name}>" + (m.HasProperty("_EmissionColor") ? " em=" + m.GetColor("_EmissionColor") + (m.IsKeywordEnabled("_EMISSION") ? "ON" : "off") : "") : $"[{i}]NULL"));

    [MenuItem("Tepet/aa Ver varios (esferas laser outlines)")]
    static void Ver()
    {
        var sb = new StringBuilder();
        sb.AppendLine("##### ESFERAS");
        foreach (var rs in Object.FindObjectsByType<RotateSphere>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine("ESFERA " + Ruta(rs.transform));
            foreach (var r in rs.GetComponentsInChildren<Renderer>(true)) sb.AppendLine("  R " + Ruta(r.transform) + " act=" + r.gameObject.activeInHierarchy + " :: " + Mats(r));
            var so = new SerializedObject(rs);
            var pm = so.FindProperty("puzzleManager").objectReferenceValue as SpherePuzzleManager;
            if (pm) { var sr = new SerializedObject(pm).FindProperty("sphereRenderer").objectReferenceValue as Renderer; sb.AppendLine("  manager " + Ruta(pm.transform) + " sphereRenderer=" + (sr ? Ruta(sr.transform) + " :: " + Mats(sr) : "null")); }
            var ai = so.FindProperty("allImages");
            for (int i = 0; i < ai.arraySize; i++) { var t = ai.GetArrayElementAtIndex(i).objectReferenceValue as Transform; if (t) { var r = t.GetComponent<Renderer>(); sb.AppendLine("  img " + Ruta(t) + (r ? " :: " + Mats(r) : "")); } }
            // cosas cerca
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (r.transform.IsChildOf(rs.transform)) continue;
                float d = Vector3.Distance(r.bounds.center, rs.transform.position);
                if (d < 2.5f) sb.AppendLine($"  cerca d={d:F2} {Ruta(r.transform)} act={r.gameObject.activeInHierarchy} :: " + Mats(r));
            }
        }
        sb.AppendLine("##### LASER ANILLOS");
        foreach (var m in Object.FindObjectsByType<Lvl4_PuzzleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var laser = new SerializedObject(m).FindProperty("laser").objectReferenceValue as GameObject;
            sb.AppendLine("LVL4 " + Ruta(m.transform) + " laser=" + (laser ? Ruta(laser.transform) + " act=" + laser.activeSelf : "null"));
            if (laser)
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    float d = Vector3.Distance(r.bounds.center, laser.transform.position);
                    if (d < 3f) sb.AppendLine($"  cerca d={d:F2} {Ruta(r.transform)} act={r.gameObject.activeInHierarchy} :: " + Mats(r));
                }
            if (laser) foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (Vector3.Distance(l.transform.position, laser.transform.position) < 3f) sb.AppendLine("  LUZ " + Ruta(l.transform) + " act=" + l.gameObject.activeInHierarchy + " col=" + l.color + " int=" + l.intensity);
        }
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.transform.parent && r.transform.parent.name.StartsWith("Baston Laser")) sb.AppendLine("BASTON " + Ruta(r.transform) + " act=" + r.gameObject.activeInHierarchy + " :: " + Mats(r));
        sb.AppendLine("##### OUTLINES");
        var colores = new System.Collections.Generic.Dictionary<string, int>();
        foreach (var o in Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(o);
            var c = so.FindProperty("outlineColor"); var w = so.FindProperty("outlineWidth"); var mode = so.FindProperty("outlineMode");
            string key = (c != null ? c.colorValue.ToString() : "?") + " w=" + (w != null ? w.floatValue : -1) + " mode=" + (mode != null ? mode.enumNames[mode.enumValueIndex] : "?");
            colores[key] = colores.TryGetValue(key, out int n) ? n + 1 : 1;
            sb.AppendLine("OUT " + key + " :: " + Ruta(o.transform));
        }
        sb.AppendLine("##### RESUMEN OUTLINES");
        foreach (var kv in colores.OrderByDescending(k => k.Value)) sb.AppendLine(kv.Value + "x " + kv.Key);
        System.IO.File.WriteAllText("ver_varios.txt", sb.ToString());
        Debug.Log("[Varios] ver_varios.txt");
    }
}
