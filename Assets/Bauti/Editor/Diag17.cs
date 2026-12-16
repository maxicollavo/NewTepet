using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
using System.Linq;

public static class Diag17
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Diag 17 (particulas, cocodrilo, sensibilidad)")]
    static void Ver()
    {
        var sb = new StringBuilder();
        sb.AppendLine("##### PARTICULAS");
        foreach (var ps in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(ps.transform);
            if (!r.Contains("ParticleGem")) continue;
            var m = ps.sharedMaterial;
            sb.AppendLine(r + " mat=" + (m ? m.name + " <" + m.shader.name + "> supported=" + m.shader.isSupported + " " + AssetDatabase.GetAssetPath(m) : "null") + " mode=" + ps.renderMode);
            if (m) { var s = m.shader; for (int i = 0; i < s.GetPropertyCount(); i++) { var n = s.GetPropertyName(i); var ty = s.GetPropertyType(i); if (ty == UnityEngine.Rendering.ShaderPropertyType.Texture) { var t = m.GetTexture(n); sb.AppendLine("     " + n + " = " + (t ? t.name : "-")); } else if (ty == UnityEngine.Rendering.ShaderPropertyType.Color) sb.AppendLine("     " + n + " = " + m.GetColor(n)); } }
        }
        sb.AppendLine("##### SALAS COCODRILO / ESCARABAJO");
        foreach (var n in new[] { "LizardPuzzleRoom", "BeetlePuzzleRoom" })
        {
            var go = GameObject.Find(n); if (!go) continue;
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (!mb) continue;
                string tn = mb.GetType().Name;
                if (tn.Contains("Outline") || tn.Contains("Enter") || tn.Contains("Interact") || tn.Contains("River") || tn.Contains("Puzzle"))
                {
                    var c = mb.GetComponent<Collider>();
                    sb.AppendLine(n + ": " + tn + " en=" + mb.enabled + " :: " + Ruta(mb.transform) + " act=" + mb.gameObject.activeInHierarchy + " coll=" + (c ? c.enabled.ToString() : "no") + " outline=" + (mb.GetComponent<Outline>() ? "si" : "NO"));
                }
            }
        }
        sb.AppendLine("##### SENSIBILIDAD EN SCRIPTS");
        foreach (var f in Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories))
        {
            if (f.Replace('\\', '/').Contains("/Bauti/Editor/")) continue;
            var lines = File.ReadAllLines(f);
            for (int i = 0; i < lines.Length; i++)
            {
                string l = lines[i].ToLower();
                if (l.Contains("sensib") || l.Contains("sensitiv") || l.Contains("playerprefs") || l.Contains("mousespeed") || l.Contains("mouse speed"))
                    sb.AppendLine(f + ":" + (i + 1) + ": " + lines[i].Trim());
            }
        }
        sb.AppendLine("##### ESCENAS EN BUILD");
        foreach (var s in EditorBuildSettings.scenes) sb.AppendLine((s.enabled ? "ON  " : "off ") + s.path);
        File.WriteAllText("ver_diag17.txt", sb.ToString());
        Debug.Log("[Diag17] listo");
    }
}
