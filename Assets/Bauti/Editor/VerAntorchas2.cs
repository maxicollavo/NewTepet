using UnityEngine;
using UnityEditor;
using System.Text;
using System.Linq;
using System.Collections.Generic;

public static class VerAntorchas2
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver antorchas sin fuego")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var mallas = new HashSet<Mesh>();
        foreach (var n in new[] { "sosten de antorcha (5)", "Antorcha (3)", "antorcha 3" })
        {
            var go = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(t => t.name == n);
            if (go) foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true)) if (mf.sharedMesh) { mallas.Add(mf.sharedMesh); sb.AppendLine("malla de " + n + ": " + mf.sharedMesh.name); }
        }
        var fuegos = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var vistos = new HashSet<Transform>();
        foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!mf.sharedMesh || !mallas.Contains(mf.sharedMesh)) continue;
            var raiz = mf.transform.parent ? mf.transform.parent : mf.transform;
            if (!vistos.Add(raiz)) continue;
            var pos = mf.GetComponent<Renderer>().bounds.center;
            bool fuego = fuegos.Any(p => p.gameObject.activeInHierarchy && Vector3.Distance(p.transform.position, pos) < 1.2f);
            sb.AppendLine((fuego ? "CON fuego  " : "SIN fuego  ") + Ruta(raiz) + " pos=" + pos);
        }
        System.IO.File.WriteAllText("ver_antorchas2.txt", sb.ToString());
        Debug.Log("[Antorchas2] listo");
    }

    [MenuItem("Tepet/aa Ver mallas de antorcha")]
    static void VerMallas()
    {
        var sb = new StringBuilder();
        var fuegos = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!mf.sharedMesh) continue;
            string m = (mf.sharedMesh.name + " " + mf.name + " " + (mf.transform.parent ? mf.transform.parent.name : "")).ToLower();
            if (!(m.Contains("antorch") || m.Contains("torch") || m.Contains("palo") || m.Contains("sosten") || m.Contains("cuenco") || m.Contains("braser") || m.Contains("fuego") || m.Contains("fire"))) continue;
            string r = Ruta(mf.transform);
            if (r.StartsWith("Sala SUBTERRANEA/Luces") || r.StartsWith("Sala 4/Antorchas") || r.StartsWith("Sala 3/") || r.StartsWith("LevelOneEnvironment") || r.StartsWith("TutorialEnvironment") || r.StartsWith("antorchas de piso")) continue;
            var pos = mf.GetComponent<Renderer>().bounds.center;
            bool fuego = fuegos.Any(p => p.gameObject.activeInHierarchy && Vector3.Distance(p.transform.position, pos) < 1.2f);
            sb.AppendLine((fuego ? "CON " : "SIN ") + r + " malla=" + mf.sharedMesh.name + " pos=" + pos + " act=" + mf.gameObject.activeInHierarchy);
        }
        System.IO.File.WriteAllText("ver_antorchas3.txt", sb.ToString());
        Debug.Log("[Antorchas3] listo");
    }
}
