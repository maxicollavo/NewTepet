using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;

public static class VerAhnk
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver ahnk")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string p = Ruta(r.transform).ToLower();
            if (!(p.Contains("ahnk") || p.Contains("ankh") || p.Contains("anj"))) continue;
            sb.AppendLine("R " + Ruta(r.transform) + " act=" + r.gameObject.activeInHierarchy + " pos=" + r.bounds.center);
            foreach (var m in r.sharedMaterials) if (m)
            {
                sb.AppendLine("   mat " + m.name + " <" + m.shader.name + "> " + AssetDatabase.GetAssetPath(m));
                foreach (var n in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap", "_EmissionMap" }) if (m.HasProperty(n) && m.GetTexture(n)) sb.AppendLine("      " + n + " = " + m.GetTexture(n).name);
                if (m.HasProperty("_BaseColor")) sb.AppendLine("      _BaseColor = " + m.GetColor("_BaseColor") + " metal=" + (m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : -1) + " smooth=" + (m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness") : -1));
            }
            // vecinos: la puerta y lo que la rodea
            foreach (var o in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (o == r) continue;
                float d = Vector3.Distance(o.bounds.center, r.bounds.center);
                if (d < 2.5f) sb.AppendLine($"   cerca d={d:F2} {Ruta(o.transform)} mats={string.Join(",", o.sharedMaterials.Where(x => x).Select(x => x.name))}");
            }
        }
        // materiales dorados disponibles
        foreach (var g in AssetDatabase.FindAssets("t:Material Gold")) sb.AppendLine("ORO " + AssetDatabase.GUIDToAssetPath(g));
        foreach (var g in AssetDatabase.FindAssets("t:Material Dorado")) sb.AppendLine("ORO " + AssetDatabase.GUIDToAssetPath(g));
        foreach (var g in AssetDatabase.FindAssets("t:Material Ahnk")) sb.AppendLine("MAT-AHNK " + AssetDatabase.GUIDToAssetPath(g));
        foreach (var g in AssetDatabase.FindAssets("Ahnk")) sb.AppendLine("ASSET " + AssetDatabase.GUIDToAssetPath(g));
        System.IO.File.WriteAllText("ver_ahnk.txt", sb.ToString());
        Debug.Log("[Ahnk] ver_ahnk.txt");
    }
}
