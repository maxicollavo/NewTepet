using UnityEngine;
using UnityEditor;
using System.Text;

public static class VerMesaGemas
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver mesa y gemas")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var o in Object.FindObjectsByType<Outline>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(o.transform);
            if (!r.StartsWith("Nivel 4") && !r.Contains("Anillo") && !r.Contains("Mesa")) continue;
            sb.AppendLine("OUTLINE en " + r + " cubre:");
            foreach (var re in o.GetComponentsInChildren<Renderer>(true)) sb.AppendLine("     " + Ruta(re.transform));
        }
        foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string r = Ruta(ps.transform);
            if (!r.Contains("Moneda") && !r.Contains("Gema") && !r.Contains("Stand")) continue;
            var m = ps.main;
            sb.AppendLine("PS " + r + " color=" + m.startColor.color + " mode=" + m.startColor.mode + " act=" + ps.gameObject.activeInHierarchy + " playOnAwake=" + m.playOnAwake + " loop=" + m.loop);
        }
        System.IO.File.WriteAllText("ver_mesa_gemas.txt", sb.ToString());
        Debug.Log("[MesaGemas] listo");
    }
}
