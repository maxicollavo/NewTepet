using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEditor;
using System.Text;

public static class VerCuencos
{
    static void Arbol(Transform t, StringBuilder sb, int n)
    {
        var comps = string.Join(",", System.Array.ConvertAll(t.GetComponents<Component>(), c => c ? c.GetType().Name : "null"));
        sb.AppendLine(new string(' ', n * 2) + t.name + " act=" + t.gameObject.activeSelf + " lp=" + t.localPosition + " [" + comps + "]");
        if (n < 4) foreach (Transform c in t) Arbol(c, sb, n + 1);
    }
    [MenuItem("Tepet/aa Ver cuencos")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var n in new[] { "BeetlePuzzleRoom", "LizardPuzzleRoom" })
        {
            var go = GameObject.Find(n);
            if (!go) { sb.AppendLine("no " + n); continue; }
            var c = go.transform.Find("Cuencos");
            sb.AppendLine("##### " + n);
            if (c) Arbol(c, sb, 0); else Arbol(go.transform, sb, 0);
        }
        System.IO.File.WriteAllText("ver_cuencos.txt", sb.ToString());
        Debug.Log("[Cuencos] listo");
    }

    // el fuego y la luz del cuenco de la sala del escarabajo estaban corridos: los pongo igual que en la del cocodrilo
    [MenuItem("Tepet/aa Fuego cuenco escarabajo")]
    static void Fuego()
    {
        var b = GameObject.Find("BeetlePuzzleRoom/Cuencos/Cuenco 4");
        var l = GameObject.Find("LizardPuzzleRoom/Cuencos/Cuenco 2");
        if (!b || !l) { Debug.LogError("[Cuencos] no encontre los cuencos"); return; }
        foreach (var n in new[] { "fireParticle2 cuenco", "Spot Light" })
        {
            var tb = b.transform.Find(n); var tl = l.transform.Find(n);
            if (!tb || !tl) continue;
            Undo.RecordObject(tb, "fuego cuenco");
            tb.localPosition = tl.localPosition; tb.localRotation = tl.localRotation; tb.localScale = tl.localScale;
            EditorUtility.SetDirty(tb);
            Debug.Log("[Cuencos] " + n + " acomodado");
        }
        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
    }
}
