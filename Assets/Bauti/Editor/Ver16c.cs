using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;

public static class Ver16c
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver anillos emisivos")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var vistos = new System.Collections.Generic.HashSet<Material>();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string p = Ruta(r.transform);
            if (!(p.StartsWith("Nivel 4") || p.StartsWith("Baston Laser"))) continue;
            foreach (var m in r.sharedMaterials)
            {
                if (!m) continue;
                bool em = (m.HasProperty("_EmissionColor") && m.IsKeywordEnabled("_EMISSION") && m.GetColor("_EmissionColor").maxColorComponent > 0.001f) || m.shader.name.Contains("Graph") || m.shader.name.Contains("Tepet");
                if (!em) continue;
                sb.AppendLine("R " + p + " act=" + r.gameObject.activeInHierarchy + " mat=" + m.name + " <" + m.shader.name + ">");
                if (vistos.Add(m))
                {
                    var s = m.shader;
                    for (int i = 0; i < s.GetPropertyCount(); i++)
                    {
                        var n = s.GetPropertyName(i); var ty = s.GetPropertyType(i);
                        if (ty == UnityEngine.Rendering.ShaderPropertyType.Color) sb.AppendLine("     " + n + " = " + m.GetColor(n));
                        else if (ty == UnityEngine.Rendering.ShaderPropertyType.Float || ty == UnityEngine.Rendering.ShaderPropertyType.Range) sb.AppendLine("     " + n + " = " + m.GetFloat(n));
                    }
                }
            }
        }
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        { string p = Ruta(l.transform); if (p.StartsWith("Nivel 4") || p.StartsWith("Baston")) sb.AppendLine("LUZ " + p + " act=" + l.gameObject.activeInHierarchy + " en=" + l.enabled + " col=" + l.color + " int=" + l.intensity); }
        System.IO.File.WriteAllText("ver_16c.txt", sb.ToString());
        Debug.Log("[16c] listo");
    }
}
