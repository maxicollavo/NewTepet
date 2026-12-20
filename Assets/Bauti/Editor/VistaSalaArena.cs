using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public static class VistaSalaArena
{
    [MenuItem("Tepet/aa Vista cenital sala arena")]
    static void Vista()
    {
        var piso = GameObject.Find("Collider Piso Esfinge");
        if (!piso) return;
        var b = piso.GetComponent<Collider>().bounds;
        float techo = b.max.y + 3.2f;
        var ocultar = new List<GameObject>();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            var rb = r.bounds;
            if (!rb.Intersects(new Bounds(b.center, b.size + new Vector3(4, 40, 4)))) continue;
            if (rb.min.y > techo || (rb.size.x > 30 && rb.size.z > 30 && rb.center.y > b.max.y + 2)) ocultar.Add(r.gameObject);
        }
        SceneVisibilityManager.instance.Hide(ocultar.ToArray(), false);
        var sv = SceneView.lastActiveSceneView;
        sv.orthographic = true;
        sv.LookAt(new Vector3(b.center.x, b.max.y, b.center.z), Quaternion.Euler(90, 0, 0), Mathf.Max(b.size.x, b.size.z) * 0.55f, true, true);
        sv.Repaint();
        var sb = new StringBuilder();
        sb.AppendLine("ocultos=" + ocultar.Count + " centro=" + b.center + " size=" + b.size);
        // materiales de vasijas
        for (int i = 1; i <= 5; i++)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Vasija" + i + "_Pivot.prefab");
            var pv = p.GetComponentInChildren<PlateVase>(true);
            var m = pv.GetComponent<Renderer>().sharedMaterial;
            sb.AppendLine("Vasija" + i + " mat=" + AssetDatabase.GetAssetPath(m) + " base=" + Tex(m, "_BaseMap") + " emi=" + Tex(m, "_EmissionMap") + " emiCol=" + (m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor").ToString() : "-") + " kw=" + string.Join(" ", m.shaderKeywords));
        }
        File.WriteAllText("ver_vista.txt", sb.ToString());
    }

    [MenuItem("Tepet/aa Vista normal (mostrar todo)")]
    static void Normal()
    {
        SceneVisibilityManager.instance.ShowAll();
        var sv = SceneView.lastActiveSceneView; sv.orthographic = false; sv.Repaint();
    }

    static string Tex(Material m, string p) { if (!m.HasProperty(p)) return "-"; var t = m.GetTexture(p); return t ? AssetDatabase.GetAssetPath(t) : "null"; }
}
