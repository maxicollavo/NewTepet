using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Text;

public static class TestSala4
{
    static double t0;
    static StringBuilder sb = new StringBuilder();
    static StatueManager sm;

    [MenuItem("Tepet/aa Test sala 4")]
    static void Run()
    {
        if (!Application.isPlaying) { Debug.Log("[S4] entrar a play primero"); return; }

        foreach (var m in Object.FindObjectsByType<StatueManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (m.gameObject.name.Contains("Cat")) sm = m;

        var ctw = Object.FindFirstObjectByType<CatTorchOnWin>(FindObjectsInactive.Include);
        var tm = (TorchManager)typeof(CatTorchOnWin).GetField("manager", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(ctw);

        Log("antes");
        tm.TorchOnWinAction?.Invoke(tm);
        Log("tras antorchas");

        var si = (StatueInteractor)typeof(StatueManager).GetField("statueInteractor", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(sm);
        si.Interact();
        Log("tras estatua");

        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup - t0 < 6) return;
        EditorApplication.update -= Tick;
        Log("6s despues");
        System.IO.File.WriteAllText("ver_sala4.txt", sb.ToString());
        Debug.Log("[S4] listo");
    }

    static void Log(string et)
    {
        sb.AppendLine("== " + et);
        var f = BindingFlags.NonPublic | BindingFlags.Instance;
        var si = (StatueInteractor)typeof(StatueManager).GetField("statueInteractor", f).GetValue(sm);
        sb.AppendLine("gato coll " + si.GetComponent<BoxCollider>().enabled);

        foreach (var n in new[] { "firstHieroglyphic", "secondHieroglyphic" })
        {
            var g = (GameObject)typeof(StatueManager).GetField(n, f).GetValue(sm);
            sb.AppendLine(n + " " + (g ? g.name + " activeInH=" + g.activeInHierarchy : "null"));
        }

        foreach (var n in new[] { "firstTracker", "secondTracker" })
        {
            var tr = (TrackerManager)typeof(StatueManager).GetField(n, f).GetValue(sm);
            if (!tr) { sb.AppendLine(n + " null"); continue; }
            sb.AppendLine(n + " " + tr.name + " active=" + tr.gameObject.activeInHierarchy);

            var list = (System.Collections.IEnumerable)typeof(TrackerManager).GetField("interactors", f | BindingFlags.Public).GetValue(tr);
            foreach (var o in list)
            {
                var c = o as Component;
                if (!c) { sb.AppendLine("  inter null"); continue; }
                var b = c.GetComponent<Collider>();
                sb.AppendLine("  inter " + c.name + " act=" + c.gameObject.activeInHierarchy + " coll=" + (b ? b.enabled.ToString() : "none") + " layer=" + LayerMask.LayerToName(c.gameObject.layer));
            }
        }
    }
}