using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;

public static class VerBotonFalso
{
    [MenuItem("Tepet/Nivel 1/Ver boton escondido")]
    static void Ver()
    {
        var b = Object.FindFirstObjectByType<FakeButtonBehaviour>(FindObjectsInactive.Include);
        var sb = new StringBuilder();
        var r = b.GetComponent<Renderer>();
        sb.AppendLine("pos=" + b.transform.position.ToString("F3") + " rot=" + b.transform.eulerAngles + " lossy=" + b.transform.lossyScale.ToString("F4"));
        if (r) sb.AppendLine("bounds c=" + r.bounds.center.ToString("F3") + " size=" + r.bounds.size.ToString("F3"));
        var c = r ? r.bounds.center : b.transform.position;
        foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left, Vector3.up, Vector3.down })
            foreach (var h in Physics.RaycastAll(c, d, 3f, ~0, QueryTriggerInteraction.Ignore))
                sb.AppendLine(" dir " + d + " dist=" + h.distance.ToString("F3") + " " + h.collider.name + " n=" + h.normal.ToString("F2"));
        var p = b.transform.parent; sb.AppendLine("padre=" + (p ? p.name : "-"));
        if (p) foreach (Transform t in p) { var rr = t.GetComponent<Renderer>(); sb.AppendLine("  hermano " + t.name + (rr ? " c=" + rr.bounds.center.ToString("F2") + " s=" + rr.bounds.size.ToString("F2") : "")); }
        File.WriteAllText("ver_boton.txt", sb.ToString());
    }
}
