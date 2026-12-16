using UnityEngine;
using UnityEditor;
using System.Text;

public static class VerPisoEsfinge
{
    static string Ruta(Transform t) { string s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    [MenuItem("Tepet/aa Ver piso esfinge")]
    static void Ver()
    {
        var sb = new StringBuilder();
        var sala = GameObject.Find("Sala SUBTERRANEA");
        sb.AppendLine("sala " + (sala ? sala.transform.position.ToString() : "null"));
        var cont = new System.Collections.Generic.Dictionary<string, int>();
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var b = c.bounds;
            // todo lo que este en la zona de la sala (y entre -20 y -10)
            if (b.center.y < -20f || b.center.y > -10f) continue;
            string p = Ruta(c.transform);
            string grupo = c.transform.parent ? Ruta(c.transform.parent) : "(raiz)";
            sb.AppendLine($"{c.GetType().Name} en={c.enabled} act={c.gameObject.activeInHierarchy} trig={c.isTrigger} layer={LayerMask.LayerToName(c.gameObject.layer)} min={b.min} max={b.max} :: {p}");
            cont[grupo] = cont.TryGetValue(grupo, out int n) ? n + 1 : 1;
        }
        sb.AppendLine("##### GRUPOS");
        foreach (var kv in cont) sb.AppendLine(kv.Value + "x " + kv.Key);
        System.IO.File.WriteAllText("ver_piso.txt", sb.ToString());
        Debug.Log("[Piso] ver_piso.txt");
    }
}
