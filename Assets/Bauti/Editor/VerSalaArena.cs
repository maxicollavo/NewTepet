using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
using System.Linq;

public static class VerSalaArena
{
    [MenuItem("Tepet/aa Ver sala arena")]
    static void Ver()
    {
        var sb = new StringBuilder();
        sb.AppendLine("== ASSETS UI/ARENA ==");
        foreach (var q in new[] { "vasij", "jarr", "arena", "sand", "vase", "nivel" })
            foreach (var g in AssetDatabase.FindAssets(q + " t:Texture2D"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (p.Contains("/UI") || p.Contains("UI") || p.Contains("Sprite") || p.Contains("2D") || p.Contains("Valen"))
                    sb.AppendLine("  [" + q + "] " + p);
            }
        sb.AppendLine("== TEXTURAS en carpetas UI recientes ==");
        foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            if (!p.ToLower().Contains("ui")) continue;
            var fi = new FileInfo(p);
            if (fi.Exists && (System.DateTime.Now - fi.LastWriteTime).TotalDays < 25) sb.AppendLine("  " + p + " " + fi.LastWriteTime.ToString("MM-dd"));
        }
        sb.AppendLine("== CANVAS / UI en escena ==");
        foreach (var c in Resources.FindObjectsOfTypeAll<Canvas>().Where(c => c.gameObject.scene.IsValid() && c.transform.parent == null || (c.gameObject.scene.IsValid() && c.isRootCanvas)))
        {
            sb.AppendLine("  CANVAS " + Ruta(c.transform) + " active=" + c.gameObject.activeInHierarchy);
            foreach (Transform t in c.transform) sb.AppendLine("     " + t.name + " active=" + t.gameObject.activeSelf + " hijos=" + t.childCount);
        }
        var p1 = GameObject.Find("PressurePlate1");
        if (p1)
        {
            var root = p1.transform; while (root.parent != null) root = root.parent;
            sb.AppendLine("== SALA: raiz de PressurePlate1 = " + root.name + " ruta=" + Ruta(p1.transform));
            foreach (Transform t in root) sb.AppendLine("  " + t.name + " active=" + t.gameObject.activeSelf + " pos=" + t.position.ToString("F1") + " hijos=" + t.childCount);
            foreach (var n in new[] { "PressurePlate1", "PressurePlate2", "PressurePlate3", "PressurePlate4", "PressurePlate5" })
            { var g = GameObject.Find(n); if (g) sb.AppendLine("  " + n + " pos=" + g.transform.position.ToString("F2")); }
        }
        foreach (var s in Object.FindObjectsByType<SandWaterfallInteract>(FindObjectsInactive.Include, FindObjectsSortMode.None)) sb.AppendLine("  Cascada " + Ruta(s.transform) + " pos=" + s.transform.position.ToString("F2"));
        var piso = GameObject.Find("Collider Piso Esfinge");
        if (piso)
        {
            var b = piso.GetComponent<Collider>().bounds;
            sb.AppendLine("== GRILLA (piso " + b.center.ToString("F1") + " size " + b.size.ToString("F1") + ") ==");
            for (float x = b.min.x + 1.5f; x < b.max.x; x += 2.5f)
                for (float z = b.min.z + 1.5f; z < b.max.z; z += 2.5f)
                {
                    var o = new Vector3(x, b.max.y + 12f, z);
                    if (Physics.Raycast(o, Vector3.down, out var hit, 40f, ~0, QueryTriggerInteraction.Ignore))
                        sb.AppendLine("  " + x.ToString("F1") + "," + z.ToString("F1") + " -> y=" + hit.point.y.ToString("F2") + " " + hit.collider.name);
                }
        }
        var v5 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija5_Pivot.prefab");
        var v3 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija3_Pivot.prefab");
        foreach (var p in new[] { v3, v5 })
            foreach (var mf in p.GetComponentsInChildren<MeshFilter>(true))
                sb.AppendLine("MESH " + p.name + "/" + mf.name + " mesh=" + (mf.sharedMesh ? mf.sharedMesh.name : "-") + " bounds=" + (mf.sharedMesh ? mf.sharedMesh.bounds.ToString("F4") : "-") + " lpos=" + mf.transform.localPosition.ToString("F3") + " lscale=" + mf.transform.localScale.ToString("F3") + " mat=" + string.Join(",", mf.GetComponent<Renderer>().sharedMaterials.Select(m => m ? m.name + "(" + m.shader.name + ")" : "-")));
        File.WriteAllText("ver_sala_arena.txt", sb.ToString());
        Debug.Log("ver sala arena ok");
    }
    static string Ruta(Transform t) { string s = t.name; while (t.parent != null) { t = t.parent; s = t.name + "/" + s; } return s; }
}
