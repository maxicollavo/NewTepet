using UnityEngine;
using UnityEditor;
using System.Text;

public static class VerTrails
{
    static string Ruta(Transform t) { if (!t) return "null"; string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver laser jeroglificos")]
    static void Ver()
    {
        var sb = new StringBuilder();
        foreach (var tm in Object.FindObjectsByType<TrackerManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(tm);
            var trail = so.FindProperty("trail").objectReferenceValue as FollowMouseClick;
            var curvas = so.FindProperty("curveTrackers");
            Vector3 centro = Vector3.zero; int n = 0;
            for (int i = 0; i < curvas.arraySize; i++) { var c = curvas.GetArrayElementAtIndex(i).objectReferenceValue as Component; if (c) { var r = c.GetComponentInChildren<Renderer>(); centro += r ? r.bounds.center : c.transform.position; n++; } }
            if (n > 0) centro /= n;
            sb.AppendLine("TRACKER " + Ruta(tm.transform) + " curvas=" + curvas.arraySize + " centro=" + centro);
            if (trail)
            {
                var lr = trail.emitterObject ? trail.emitterObject.GetComponent<LineRenderer>() : null;
                sb.AppendLine("   trail " + Ruta(trail.transform) + " pos=" + trail.transform.position + " fwd=" + trail.transform.forward + " emitter=" + Ruta(trail.emitterObject) + " line=" + (lr != null) + (lr ? " lineEn=" + lr.enabled + " mat=" + (lr.sharedMaterial ? lr.sharedMaterial.name : "-") + " w=" + lr.widthMultiplier : ""));
            }
            else sb.AppendLine("   SIN TRAIL");
        }
        System.IO.File.WriteAllText("ver_trails.txt", sb.ToString());
        Debug.Log("[Trails] listo");
    }
}
